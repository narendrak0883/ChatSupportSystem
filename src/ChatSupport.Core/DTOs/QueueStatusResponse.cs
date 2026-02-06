namespace ChatSupport.Core.DTOs
{
    public class QueueStatusResponse
    {
        public int CurrentQueueLength { get; set; }
        public int MaxQueueLength { get; set; }
        public string ActiveTeam { get; set; } = string.Empty;
        public bool IsOverflowActive { get; set; }
        public int TotalCapacity { get; set; }
        public int UsedCapacity { get; set; }
        public int AvailableCapacity { get; set; }
        public int OverflowQueueLength { get; set; }
        public int OverflowMaxQueueLength { get; set; }
    }
}
