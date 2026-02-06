using ChatSupport.Core.Enums;

namespace ChatSupport.Core.Entities
{
    public class ChatSession
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastPollAt { get; set; }
        public SessionStatus Status { get; set; }
        public Guid? AssignedAgentId { get; set; }
        public int PollCount { get; set; }
        public int MissedPollCount { get; set; }
        public bool IsFromOverflow { get; set; }
    }
}
