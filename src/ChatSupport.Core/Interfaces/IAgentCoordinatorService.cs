using ChatSupport.Core.DTOs;
using ChatSupport.Core.Entities;

namespace ChatSupport.Core.Interfaces
{
    public interface IAgentCoordinatorService
    {
        Task AssignPendingSessionsAsync();
        Task<Agent?> GetNextAvailableAgentAsync();
        Task<bool> AssignSessionToAgentAsync(Guid sessionId, Guid agentId);
        Task<bool> ReleaseAgentSlotAsync(Guid agentId);
        Task<AgentListResponse> GetAgentStatusAsync();
        Task<bool> ActivateOverflowAsync();
        Task<bool> DeactivateOverflowAsync();
        bool IsOverflowActive { get; }
    }
}
