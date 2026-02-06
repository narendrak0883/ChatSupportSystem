using ChatSupport.Core.DTOs;
using ChatSupport.Core.Entities;
using ChatSupport.Core.Enums;
using ChatSupport.Core.Interfaces;

namespace ChatSupport.Infrastructure.Services
{
    public class AgentCoordinatorService : IAgentCoordinatorService
    {
        private readonly IDataStore _dataStore;
        private readonly IShiftService _shiftService;
        private readonly SemaphoreSlim _semaphore = new(1, 1);
        private bool _isOverflowActive;
        private int _roundRobinCounter;

        public bool IsOverflowActive => _isOverflowActive;

        public AgentCoordinatorService(IDataStore dataStore, IShiftService shiftService)
        {
            _dataStore = dataStore;
            _shiftService = shiftService;
            _isOverflowActive = false;
            _roundRobinCounter = 0;
        }

        public async Task AssignPendingSessionsAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                await AssignFromQueue(false);

                if (_isOverflowActive)
                {
                    await AssignFromQueue(true);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private async Task AssignFromQueue(bool isOverflow)
        {
            var queueSnapshot = _dataStore.GetQueueSnapshot(isOverflow);

            foreach (var sessionId in queueSnapshot)
            {
                var session = _dataStore.GetSession(sessionId);
                if (session == null || session.Status != SessionStatus.Queued)
                {
                    _dataStore.RemoveFromQueue(sessionId, isOverflow);
                    continue;
                }

                var agent = await GetNextAvailableAgentForQueue(isOverflow);
                if (agent == null)
                {
                    break;
                }

                await AssignSessionToAgentInternalAsync(session, agent, isOverflow);
            }
        }

        private async Task<Agent?> GetNextAvailableAgentForQueue(bool isOverflow)
        {
            IEnumerable<Agent> agents;

            if (isOverflow)
            {
                agents = _dataStore.GetAgentsByTeam(TeamType.Overflow);
            }
            else
            {
                var currentTeam = _shiftService.GetCurrentTeam();
                agents = _dataStore.GetAgentsByTeam(currentTeam.TeamType);
            }

            var availableAgents = agents
                .Where(a => a.HasCapacity)
                .OrderBy(a => a.Seniority)
                .ThenBy(a => a.LastAssignmentOrder)
                .ToList();

            return await Task.FromResult(availableAgents.FirstOrDefault());
        }

        public async Task<Agent?> GetNextAvailableAgentAsync()
        {
            var currentTeam = _shiftService.GetCurrentTeam();
            var agents = _dataStore.GetAgentsByTeam(currentTeam.TeamType)
                .Where(a => a.HasCapacity)
                .OrderBy(a => a.Seniority)
                .ThenBy(a => a.LastAssignmentOrder)
                .ToList();

            if (!agents.Any() && _isOverflowActive)
            {
                agents = _dataStore.GetAgentsByTeam(TeamType.Overflow)
                    .Where(a => a.HasCapacity)
                    .OrderBy(a => a.Seniority)
                    .ThenBy(a => a.LastAssignmentOrder)
                    .ToList();
            }

            return await Task.FromResult(agents.FirstOrDefault());
        }

        public async Task<bool> AssignSessionToAgentAsync(Guid sessionId, Guid agentId)
        {
            await _semaphore.WaitAsync();
            try
            {
                var session = _dataStore.GetSession(sessionId);
                var agent = _dataStore.GetAgent(agentId);

                if (session == null || agent == null || !agent.HasCapacity)
                {
                    return false;
                }

                return await AssignSessionToAgentInternalAsync(session, agent, session.IsFromOverflow);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private async Task<bool> AssignSessionToAgentInternalAsync(ChatSession session, Agent agent, bool isOverflow)
        {
            session.AssignedAgentId = agent.Id;
            session.Status = SessionStatus.Active;
            _dataStore.UpdateSession(session);

            agent.CurrentChatCount++;
            agent.LastAssignmentOrder = ++_roundRobinCounter;
            _dataStore.UpdateAgent(agent);

            _dataStore.RemoveFromQueue(session.Id, isOverflow);

            return await Task.FromResult(true);
        }

        public async Task<bool> ReleaseAgentSlotAsync(Guid agentId)
        {
            await _semaphore.WaitAsync();
            try
            {
                var agent = _dataStore.GetAgent(agentId);
                if (agent == null)
                {
                    return false;
                }

                if (agent.CurrentChatCount > 0)
                {
                    agent.CurrentChatCount--;
                    _dataStore.UpdateAgent(agent);
                }

                if (agent.IsShiftEnding && agent.CurrentChatCount == 0)
                {
                    agent.IsShiftEnding = false;
                    _dataStore.UpdateAgent(agent);
                }

                await CheckAndDeactivateOverflowAsync();

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<AgentListResponse> GetAgentStatusAsync()
        {
            var currentTeam = _shiftService.GetCurrentTeam();
            var allAgents = new List<AgentStatusResponse>();

            foreach (var team in _dataStore.GetAllTeams())
            {
                if (team.TeamType == TeamType.Overflow && !_isOverflowActive)
                    continue;

                foreach (var agent in team.Agents)
                {
                    allAgents.Add(new AgentStatusResponse
                    {
                        Id = agent.Id,
                        Name = agent.Name,
                        Seniority = agent.Seniority.ToString(),
                        Team = team.Name,
                        CurrentChatCount = agent.CurrentChatCount,
                        MaxConcurrentChats = agent.MaxConcurrentChats,
                        IsAvailable = agent.HasCapacity && (team.TeamType == currentTeam.TeamType || (team.TeamType == TeamType.Overflow && _isOverflowActive)),
                        IsShiftEnding = agent.IsShiftEnding
                    });
                }
            }

            return await Task.FromResult(new AgentListResponse
            {
                Agents = allAgents,
                CurrentShiftTeam = currentTeam.Name,
                IsOverflowActive = _isOverflowActive
            });
        }

        public async Task<bool> ActivateOverflowAsync()
        {
            if (_isOverflowActive)
                return true;

            _isOverflowActive = true;

            var overflowAgents = _dataStore.GetAgentsByTeam(TeamType.Overflow);
            foreach (var agent in overflowAgents)
            {
                agent.IsShiftEnding = false;
                agent.CurrentChatCount = 0;
                _dataStore.UpdateAgent(agent);
            }

            return await Task.FromResult(true);
        }

        public async Task<bool> DeactivateOverflowAsync()
        {
            if (!_isOverflowActive)
                return true;

            var overflowTeam = _dataStore.GetAgentsByTeam(TeamType.Overflow);
            var hasActiveChats = overflowTeam.Any(a => a.CurrentChatCount > 0);

            if (hasActiveChats)
            {
                foreach (var agent in overflowTeam)
                {
                    agent.IsShiftEnding = true;
                    _dataStore.UpdateAgent(agent);
                }
                return await Task.FromResult(false);
            }

            _isOverflowActive = false;
            return await Task.FromResult(true);
        }

        private async Task CheckAndDeactivateOverflowAsync()
        {
            if (!_isOverflowActive)
                return;

            var currentTeam = _shiftService.GetCurrentTeam();
            var mainQueueLength = _dataStore.GetQueueLength(false);
            var overflowQueueLength = _dataStore.GetQueueLength(true);

            if (mainQueueLength < currentTeam.MaxQueueLength * 0.5 && overflowQueueLength == 0)
            {
                var overflowAgents = _dataStore.GetAgentsByTeam(TeamType.Overflow);
                var allOverflowIdle = overflowAgents.All(a => a.CurrentChatCount == 0);

                if (allOverflowIdle)
                {
                    await DeactivateOverflowAsync();
                }
            }
        }
    }
}
