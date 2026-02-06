using ChatSupport.Core.Constants;
using ChatSupport.Core.Enums;
using ChatSupport.Core.Interfaces;

namespace ChatSupport.Infrastructure.Services
{
    public class SessionMonitorService : ISessionMonitorService
    {
        private readonly IDataStore _dataStore;
        private readonly IAgentCoordinatorService _agentCoordinator;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public SessionMonitorService(IDataStore dataStore, IAgentCoordinatorService agentCoordinator)
        {
            _dataStore = dataStore;
            _agentCoordinator = agentCoordinator;
        }

        public async Task MonitorSessionsAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var activeSessions = _dataStore.GetAllSessions()
                    .Where(s => s.Status == SessionStatus.Queued || s.Status == SessionStatus.Active)
                    .ToList();

                foreach (var session in activeSessions)
                {
                    var timeSinceLastPoll = DateTime.UtcNow - session.LastPollAt;

                    if (timeSinceLastPoll.TotalSeconds >= SystemConstants.PollIntervalSeconds)
                    {
                        session.MissedPollCount++;
                        _dataStore.UpdateSession(session);

                        if (session.MissedPollCount >= SystemConstants.MaxMissedPolls)
                        {
                            await MarkSessionInactiveInternalAsync(session);
                        }
                    }
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task MarkSessionInactiveAsync(Guid sessionId)
        {
            await _semaphore.WaitAsync();
            try
            {
                var session = _dataStore.GetSession(sessionId);
                if (session == null)
                    return;

                await MarkSessionInactiveInternalAsync(session);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private async Task MarkSessionInactiveInternalAsync(ChatSupport.Core.Entities.ChatSession session)
        {
            if (session.AssignedAgentId.HasValue)
            {
                await _agentCoordinator.ReleaseAgentSlotAsync(session.AssignedAgentId.Value);
            }

            if (session.Status == SessionStatus.Queued)
            {
                _dataStore.RemoveFromQueue(session.Id, session.IsFromOverflow);
            }

            session.Status = SessionStatus.Inactive;
            _dataStore.UpdateSession(session);
        }

        public async Task CloseShiftEndingSessionsAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var shiftEndingAgents = _dataStore.GetAllAgents()
                    .Where(a => a.IsShiftEnding && a.CurrentChatCount > 0)
                    .ToList();

                if (shiftEndingAgents.Count == 0)
                    return;

                var activeSessions = _dataStore.GetAllSessions()
                    .Where(s => s.Status == SessionStatus.Active && s.AssignedAgentId.HasValue)
                    .ToList();

                var sessionsToClose = activeSessions
                    .Where(s => shiftEndingAgents.Any(a => a.Id == s.AssignedAgentId))
                    .ToList();

                if (sessionsToClose.Count == 0)
                    return;

                var sessionToClose = sessionsToClose[Random.Shared.Next(sessionsToClose.Count)];
                await CloseSessionInternalAsync(sessionToClose);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private async Task CloseSessionInternalAsync(ChatSupport.Core.Entities.ChatSession session)
        {
            if (session.AssignedAgentId.HasValue)
            {
                await _agentCoordinator.ReleaseAgentSlotAsync(session.AssignedAgentId.Value);

                var agent = _dataStore.GetAgent(session.AssignedAgentId.Value);
                if (agent != null && agent.IsShiftEnding && agent.CurrentChatCount == 0)
                {
                    agent.IsShiftEnding = false;
                    _dataStore.UpdateAgent(agent);
                }
            }

            session.Status = SessionStatus.Completed;
            _dataStore.UpdateSession(session);
        }
    }
}
