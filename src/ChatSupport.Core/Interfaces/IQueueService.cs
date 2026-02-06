using ChatSupport.Core.DTOs;
using ChatSupport.Core.Entities;

namespace ChatSupport.Core.Interfaces
{
    public interface IQueueService
    {
        Task<CreateSessionResponse> CreateSessionAsync();
        Task<PollResponse?> PollSessionAsync(Guid sessionId);
        Task<bool> EndSessionAsync(Guid sessionId);
        Task<QueueStatusResponse> GetQueueStatusAsync();
        Task<ChatSession?> GetSessionAsync(Guid sessionId);
        Task<int> GetQueuePositionAsync(Guid sessionId);
        Task<List<ChatSession>> GetQueuedSessionsAsync();
        Task<bool> DequeueSessionAsync(Guid sessionId);
    }
}
