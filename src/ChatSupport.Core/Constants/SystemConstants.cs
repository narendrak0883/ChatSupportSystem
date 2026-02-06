namespace ChatSupport.Core.Constants
{
    public static class SystemConstants
    {
        public const int BaseConcurrency = 10;
        public const double QueueMultiplier = 1.5;
        public const int PollIntervalSeconds = 1;
        public const int MaxMissedPolls = 3;
        public const int ShiftDurationHours = 8;

        public static class SeniorityMultipliers
        {
            public const double Junior = 0.4;
            public const double MidLevel = 0.6;
            public const double Senior = 0.8;
            public const double TeamLead = 0.5;
        }

        public static class ShiftTimes
        {
            public static readonly TimeOnly TeamAStart = new(0, 0);
            public static readonly TimeOnly TeamAEnd = new(8, 0);
            public static readonly TimeOnly TeamBStart = new(8, 0);
            public static readonly TimeOnly TeamBEnd = new(16, 0);
            public static readonly TimeOnly TeamCStart = new(16, 0);
            public static readonly TimeOnly TeamCEnd = new(0, 0);
        }
    }
}
