using ChatSupport.Core.Constants;
using ChatSupport.Core.Enums;

namespace ChatSupport.Core.Entities
{
    public class Team
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public TeamType TeamType { get; set; }
        public TimeOnly ShiftStart { get; set; }
        public TimeOnly ShiftEnd { get; set; }
        public List<Agent> Agents { get; set; } = new();
        public bool IsOverflowTeam => TeamType == TeamType.Overflow;

        public int Capacity => Agents.Sum(a => a.MaxConcurrentChats);

        public int MaxQueueLength => (int)(Capacity * SystemConstants.QueueMultiplier);

        public int CurrentLoad => Agents.Sum(a => a.CurrentChatCount);

        public int AvailableCapacity => Capacity - CurrentLoad;

        public bool IsOnShift(TimeOnly currentTime)
        {
            if (IsOverflowTeam)
                return false;

            if (ShiftEnd < ShiftStart)
                return currentTime >= ShiftStart || currentTime < ShiftEnd;

            return currentTime >= ShiftStart && currentTime < ShiftEnd;
        }
    }
}
