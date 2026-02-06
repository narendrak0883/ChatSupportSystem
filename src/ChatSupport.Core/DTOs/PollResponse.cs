using ChatSupport.Core.Enums;

namespace ChatSupport.Core.DTOs
{
    public class PollResponse
    {
        public Guid SessionId { get; set; }
        public SessionStatus Status { get; set; }
        public Guid? AssignedAgentId { get; set; }
        public int QueuePosition { get; set; }
    }
}
