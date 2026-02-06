namespace ChatSupport.Core.DTOs
{
    public class CreateSessionResponse
    {
        public bool Success { get; set; }
        public Guid? SessionId { get; set; }
        public string Message { get; set; } = string.Empty;
        public int QueuePosition { get; set; }
    }
}
