using ChatSupport.Core.Entities;
using ChatSupport.Core.Enums;

namespace ChatSupport.Core.Interfaces
{
    public interface IDataStore
    {
        IEnumerable<Team> GetAllTeams();
        Team? GetTeam(TeamType teamType);
        IEnumerable<Agent> GetAllAgents();
        IEnumerable<Agent> GetAgentsByTeam(TeamType teamType);
        Agent? GetAgent(Guid agentId);
        void UpdateAgent(Agent agent);

        ChatSession? GetSession(Guid sessionId);
        IEnumerable<ChatSession> GetAllSessions();
        IEnumerable<ChatSession> GetQueuedSessions();
        IEnumerable<ChatSession> GetActiveSessions();
        void AddSession(ChatSession session);
        void UpdateSession(ChatSession session);
        void RemoveSession(Guid sessionId);

        void EnqueueSession(Guid sessionId, bool isOverflow);
        Guid? DequeueSession(bool isOverflow);
        Guid? PeekQueue(bool isOverflow);
        int GetQueueLength(bool isOverflow);
        int GetQueuePosition(Guid sessionId, bool isOverflow);
        bool RemoveFromQueue(Guid sessionId, bool isOverflow);
        List<Guid> GetQueueSnapshot(bool isOverflow);
    }
}
