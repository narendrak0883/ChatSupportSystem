using System.Collections.Concurrent;
using ChatSupport.Core.Constants;
using ChatSupport.Core.Entities;
using ChatSupport.Core.Enums;
using ChatSupport.Core.Interfaces;

namespace ChatSupport.Infrastructure.Data
{
    public class InMemoryDataStore : IDataStore
    {
        private readonly ConcurrentDictionary<TeamType, Team> _teams;
        private readonly ConcurrentDictionary<Guid, Agent> _agents;
        private readonly ConcurrentDictionary<Guid, ChatSession> _sessions;
        private readonly ConcurrentQueue<Guid> _mainQueue;
        private readonly ConcurrentQueue<Guid> _overflowQueue;
        private readonly object _queueLock = new();

        public InMemoryDataStore()
        {
            _teams = new ConcurrentDictionary<TeamType, Team>();
            _agents = new ConcurrentDictionary<Guid, Agent>();
            _sessions = new ConcurrentDictionary<Guid, ChatSession>();
            _mainQueue = new ConcurrentQueue<Guid>();
            _overflowQueue = new ConcurrentQueue<Guid>();

            InitializeTeamsAndAgents();
        }

        private void InitializeTeamsAndAgents()
        {
            var teamA = CreateTeamA();
            var teamB = CreateTeamB();
            var teamC = CreateTeamC();
            var overflow = CreateOverflowTeam();

            _teams[TeamType.TeamA] = teamA;
            _teams[TeamType.TeamB] = teamB;
            _teams[TeamType.TeamC] = teamC;
            _teams[TeamType.Overflow] = overflow;

            foreach (var agent in teamA.Agents.Concat(teamB.Agents).Concat(teamC.Agents).Concat(overflow.Agents))
            {
                _agents[agent.Id] = agent;
            }
        }

        private Team CreateTeamA()
        {
            var team = new Team
            {
                Id = Guid.NewGuid(),
                Name = "Team A",
                TeamType = TeamType.TeamA,
                ShiftStart = SystemConstants.ShiftTimes.TeamAStart,
                ShiftEnd = SystemConstants.ShiftTimes.TeamAEnd,
                Agents = new List<Agent>
                {
                    new Agent { Id = Guid.NewGuid(), Name = "Alice (Team Lead)", Seniority = Seniority.TeamLead, TeamType = TeamType.TeamA },
                    new Agent { Id = Guid.NewGuid(), Name = "Bob (Mid)", Seniority = Seniority.MidLevel, TeamType = TeamType.TeamA },
                    new Agent { Id = Guid.NewGuid(), Name = "Carol (Mid)", Seniority = Seniority.MidLevel, TeamType = TeamType.TeamA },
                    new Agent { Id = Guid.NewGuid(), Name = "Dave (Junior)", Seniority = Seniority.Junior, TeamType = TeamType.TeamA }
                }
            };
            return team;
        }

        private Team CreateTeamB()
        {
            var team = new Team
            {
                Id = Guid.NewGuid(),
                Name = "Team B",
                TeamType = TeamType.TeamB,
                ShiftStart = SystemConstants.ShiftTimes.TeamBStart,
                ShiftEnd = SystemConstants.ShiftTimes.TeamBEnd,
                Agents = new List<Agent>
                {
                    new Agent { Id = Guid.NewGuid(), Name = "Eve (Senior)", Seniority = Seniority.Senior, TeamType = TeamType.TeamB },
                    new Agent { Id = Guid.NewGuid(), Name = "Frank (Mid)", Seniority = Seniority.MidLevel, TeamType = TeamType.TeamB },
                    new Agent { Id = Guid.NewGuid(), Name = "Grace (Junior)", Seniority = Seniority.Junior, TeamType = TeamType.TeamB },
                    new Agent { Id = Guid.NewGuid(), Name = "Henry (Junior)", Seniority = Seniority.Junior, TeamType = TeamType.TeamB }
                }
            };
            return team;
        }

        private Team CreateTeamC()
        {
            var team = new Team
            {
                Id = Guid.NewGuid(),
                Name = "Team C",
                TeamType = TeamType.TeamC,
                ShiftStart = SystemConstants.ShiftTimes.TeamCStart,
                ShiftEnd = SystemConstants.ShiftTimes.TeamCEnd,
                Agents = new List<Agent>
                {
                    new Agent { Id = Guid.NewGuid(), Name = "Ivan (Mid)", Seniority = Seniority.MidLevel, TeamType = TeamType.TeamC },
                    new Agent { Id = Guid.NewGuid(), Name = "Julia (Mid)", Seniority = Seniority.MidLevel, TeamType = TeamType.TeamC }
                }
            };
            return team;
        }

        private Team CreateOverflowTeam()
        {
            var team = new Team
            {
                Id = Guid.NewGuid(),
                Name = "Overflow Team",
                TeamType = TeamType.Overflow,
                ShiftStart = new TimeOnly(0, 0),
                ShiftEnd = new TimeOnly(0, 0),
                Agents = new List<Agent>
                {
                    new Agent { Id = Guid.NewGuid(), Name = "Overflow-1", Seniority = Seniority.Junior, TeamType = TeamType.Overflow },
                    new Agent { Id = Guid.NewGuid(), Name = "Overflow-2", Seniority = Seniority.Junior, TeamType = TeamType.Overflow },
                    new Agent { Id = Guid.NewGuid(), Name = "Overflow-3", Seniority = Seniority.Junior, TeamType = TeamType.Overflow },
                    new Agent { Id = Guid.NewGuid(), Name = "Overflow-4", Seniority = Seniority.Junior, TeamType = TeamType.Overflow },
                    new Agent { Id = Guid.NewGuid(), Name = "Overflow-5", Seniority = Seniority.Junior, TeamType = TeamType.Overflow },
                    new Agent { Id = Guid.NewGuid(), Name = "Overflow-6", Seniority = Seniority.Junior, TeamType = TeamType.Overflow }
                }
            };
            return team;
        }

        public IEnumerable<Team> GetAllTeams() => _teams.Values;

        public Team? GetTeam(TeamType teamType) => _teams.GetValueOrDefault(teamType);

        public IEnumerable<Agent> GetAllAgents() => _agents.Values;

        public IEnumerable<Agent> GetAgentsByTeam(TeamType teamType) =>
            _agents.Values.Where(a => a.TeamType == teamType);

        public Agent? GetAgent(Guid agentId) => _agents.GetValueOrDefault(agentId);

        public void UpdateAgent(Agent agent)
        {
            _agents[agent.Id] = agent;
            var team = _teams.GetValueOrDefault(agent.TeamType);
            if (team != null)
            {
                var existingAgent = team.Agents.FirstOrDefault(a => a.Id == agent.Id);
                if (existingAgent != null)
                {
                    var index = team.Agents.IndexOf(existingAgent);
                    team.Agents[index] = agent;
                }
            }
        }

        public ChatSession? GetSession(Guid sessionId) => _sessions.GetValueOrDefault(sessionId);

        public IEnumerable<ChatSession> GetAllSessions() => _sessions.Values;

        public IEnumerable<ChatSession> GetQueuedSessions() =>
            _sessions.Values.Where(s => s.Status == SessionStatus.Queued);

        public IEnumerable<ChatSession> GetActiveSessions() =>
            _sessions.Values.Where(s => s.Status == SessionStatus.Active);

        public void AddSession(ChatSession session) => _sessions[session.Id] = session;

        public void UpdateSession(ChatSession session) => _sessions[session.Id] = session;

        public void RemoveSession(Guid sessionId) => _sessions.TryRemove(sessionId, out _);

        public void EnqueueSession(Guid sessionId, bool isOverflow)
        {
            if (isOverflow)
                _overflowQueue.Enqueue(sessionId);
            else
                _mainQueue.Enqueue(sessionId);
        }

        public Guid? DequeueSession(bool isOverflow)
        {
            var queue = isOverflow ? _overflowQueue : _mainQueue;
            return queue.TryDequeue(out var sessionId) ? sessionId : null;
        }

        public Guid? PeekQueue(bool isOverflow)
        {
            var queue = isOverflow ? _overflowQueue : _mainQueue;
            return queue.TryPeek(out var sessionId) ? sessionId : null;
        }

        public int GetQueueLength(bool isOverflow)
        {
            return isOverflow ? _overflowQueue.Count : _mainQueue.Count;
        }

        public int GetQueuePosition(Guid sessionId, bool isOverflow)
        {
            var queue = isOverflow ? _overflowQueue : _mainQueue;
            var list = queue.ToList();
            var index = list.IndexOf(sessionId);
            return index >= 0 ? index + 1 : -1;
        }

        public bool RemoveFromQueue(Guid sessionId, bool isOverflow)
        {
            lock (_queueLock)
            {
                var sourceQueue = isOverflow ? _overflowQueue : _mainQueue;
                var tempList = new List<Guid>();
                bool found = false;

                while (sourceQueue.TryDequeue(out var id))
                {
                    if (id == sessionId)
                    {
                        found = true;
                    }
                    else
                    {
                        tempList.Add(id);
                    }
                }

                foreach (var id in tempList)
                {
                    sourceQueue.Enqueue(id);
                }

                return found;
            }
        }

        public List<Guid> GetQueueSnapshot(bool isOverflow)
        {
            var queue = isOverflow ? _overflowQueue : _mainQueue;
            return queue.ToList();
        }
    }
}
