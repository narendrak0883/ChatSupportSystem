namespace ChatSupport.Core.Interfaces
{
    public interface ITimeProvider
    {
        DateTime GetCurrentDateTime();
        TimeOnly GetCurrentTime();
        bool IsSimulatedMode { get; }
        double SimulationSpeed { get; }
        void SetSimulatedMode(bool enabled, double speed = 60.0);
        void ResetSimulation();
        TimeSpan GetElapsedSimulatedTime();
    }
}
