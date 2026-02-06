namespace ChatSupport.Core.DTOs
{
    public class ShiftStatusResponse
    {
        public string CurrentTeam { get; set; } = string.Empty;
        public string ShiftStart { get; set; } = string.Empty;
        public string ShiftEnd { get; set; } = string.Empty;
        public string CurrentTime { get; set; } = string.Empty;
        public string NextTeam { get; set; } = string.Empty;
        public string TimeUntilShiftChange { get; set; } = string.Empty;
        public bool IsSimulatedTime { get; set; }
        public string SimulationSpeedLabel { get; set; } = string.Empty;
        public string RealTime { get; set; } = string.Empty;
    }
}
