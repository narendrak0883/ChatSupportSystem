using ChatSupport.Core.Interfaces;

namespace ChatSupport.Infrastructure.Services
{
    public class SimulatedTimeProvider : ITimeProvider
    {
        private bool _isSimulatedMode;
        private double _simulationSpeed;
        private DateTime _simulationStartRealTime;
        private DateTime _simulationStartSimulatedTime;
        private readonly object _lock = new();

        public bool IsSimulatedMode => _isSimulatedMode;
        public double SimulationSpeed => _simulationSpeed;

        public SimulatedTimeProvider()
        {
            _isSimulatedMode = false;
            _simulationSpeed = 60.0;
            _simulationStartRealTime = DateTime.Now;
            _simulationStartSimulatedTime = DateTime.Now;
        }

        public DateTime GetCurrentDateTime()
        {
            lock (_lock)
            {
                if (!_isSimulatedMode)
                {
                    return DateTime.Now;
                }

                var realElapsed = DateTime.Now - _simulationStartRealTime;
                var simulatedElapsed = TimeSpan.FromTicks((long)(realElapsed.Ticks * _simulationSpeed));
                return _simulationStartSimulatedTime + simulatedElapsed;
            }
        }

        public TimeOnly GetCurrentTime()
        {
            return TimeOnly.FromDateTime(GetCurrentDateTime());
        }

        public void SetSimulatedMode(bool enabled, double speed = 60.0)
        {
            lock (_lock)
            {
                if (enabled && !_isSimulatedMode)
                {
                    _simulationStartRealTime = DateTime.Now;
                    _simulationStartSimulatedTime = DateTime.Now;
                    _simulationSpeed = speed;
                }
                else if (!enabled && _isSimulatedMode)
                {
                    _simulationStartRealTime = DateTime.Now;
                    _simulationStartSimulatedTime = DateTime.Now;
                }

                _isSimulatedMode = enabled;
                if (enabled)
                {
                    _simulationSpeed = speed;
                }
            }
        }

        public void ResetSimulation()
        {
            lock (_lock)
            {
                _simulationStartRealTime = DateTime.Now;
                _simulationStartSimulatedTime = DateTime.Now;
            }
        }

        public TimeSpan GetElapsedSimulatedTime()
        {
            lock (_lock)
            {
                if (!_isSimulatedMode)
                {
                    return TimeSpan.Zero;
                }

                var realElapsed = DateTime.Now - _simulationStartRealTime;
                return TimeSpan.FromTicks((long)(realElapsed.Ticks * _simulationSpeed));
            }
        }
    }
}
