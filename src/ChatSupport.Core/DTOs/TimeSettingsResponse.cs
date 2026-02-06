namespace ChatSupport.Core.DTOs
{
    public class TimeSettingsResponse
    {
        public bool IsSimulatedMode { get; set; }
        public double SimulationSpeed { get; set; }
        public string SimulationSpeedLabel { get; set; } = string.Empty;
        public string CurrentTime { get; set; } = string.Empty;
        public string RealTime { get; set; } = string.Empty;
    }

    public class SetTimeSettingsRequest
    {
        public bool IsSimulatedMode { get; set; }
        public double SimulationSpeed { get; set; } = 60.0;
    }
}
