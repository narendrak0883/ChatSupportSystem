using ChatSupport.Core.Constants;
using ChatSupport.Core.Enums;

namespace ChatSupport.Core.Entities
{
    public class Agent
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Seniority Seniority { get; set; }
        public TeamType TeamType { get; set; }
        public int CurrentChatCount { get; set; }
        public bool IsShiftEnding { get; set; }
        public int LastAssignmentOrder { get; set; }

        public int MaxConcurrentChats => CalculateMaxConcurrentChats();

        public bool HasCapacity => CurrentChatCount < MaxConcurrentChats && !IsShiftEnding;

        public int AvailableCapacity => MaxConcurrentChats - CurrentChatCount;

        private int CalculateMaxConcurrentChats()
        {
            double multiplier = Seniority switch
            {
                Seniority.Junior => SystemConstants.SeniorityMultipliers.Junior,
                Seniority.MidLevel => SystemConstants.SeniorityMultipliers.MidLevel,
                Seniority.Senior => SystemConstants.SeniorityMultipliers.Senior,
                Seniority.TeamLead => SystemConstants.SeniorityMultipliers.TeamLead,
                _ => SystemConstants.SeniorityMultipliers.Junior
            };

            return (int)(SystemConstants.BaseConcurrency * multiplier);
        }
    }
}
