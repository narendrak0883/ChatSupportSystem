using ChatSupport.Core.Enums;

namespace ChatSupport.Core.DTOs
{
    public class AgentStatusResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Seniority { get; set; } = string.Empty;
        public string Team { get; set; } = string.Empty;
        public int CurrentChatCount { get; set; }
        public int MaxConcurrentChats { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsShiftEnding { get; set; }
    }

    public class AgentListResponse
    {
        public List<AgentStatusResponse> Agents { get; set; } = new();
        public string CurrentShiftTeam { get; set; } = string.Empty;
        public bool IsOverflowActive { get; set; }
    }
}
