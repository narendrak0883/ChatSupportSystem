using ChatSupport.Core.DTOs;
using ChatSupport.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChatSupport.Api.Controllers
{
    [ApiController]
    [Route("api/status")]
    public class StatusController : ControllerBase
    {
        private readonly IQueueService _queueService;
        private readonly IAgentCoordinatorService _agentCoordinator;
        private readonly IShiftService _shiftService;
        private readonly ITimeProvider _timeProvider;

        public StatusController(
            IQueueService queueService,
            IAgentCoordinatorService agentCoordinator,
            IShiftService shiftService,
            ITimeProvider timeProvider)
        {
            _queueService = queueService;
            _agentCoordinator = agentCoordinator;
            _shiftService = shiftService;
            _timeProvider = timeProvider;
        }

        [HttpGet("queue")]
        public async Task<IActionResult> GetQueueStatus()
        {
            var status = await _queueService.GetQueueStatusAsync();
            return Ok(status);
        }

        [HttpGet("agents")]
        public async Task<IActionResult> GetAgentStatus()
        {
            var status = await _agentCoordinator.GetAgentStatusAsync();
            return Ok(status);
        }

        [HttpGet("shift")]
        public async Task<IActionResult> GetShiftStatus()
        {
            var status = await _shiftService.GetShiftStatusAsync();
            return Ok(status);
        }

        [HttpPost("overflow/activate")]
        public async Task<IActionResult> ActivateOverflow()
        {
            var success = await _agentCoordinator.ActivateOverflowAsync();
            return Ok(new { success, message = success ? "Overflow activated." : "Overflow already active." });
        }

        [HttpPost("overflow/deactivate")]
        public async Task<IActionResult> DeactivateOverflow()
        {
            var success = await _agentCoordinator.DeactivateOverflowAsync();
            return Ok(new {
                success,
                message = success
                    ? "Overflow deactivated."
                    : "Cannot deactivate overflow - active chats exist or overflow not active."
            });
        }

        [HttpGet("time")]
        public IActionResult GetTimeSettings()
        {
            var speedLabel = _timeProvider.IsSimulatedMode
                ? $"1 min = {_timeProvider.SimulationSpeed} min (x{_timeProvider.SimulationSpeed})"
                : "Real-time";

            return Ok(new TimeSettingsResponse
            {
                IsSimulatedMode = _timeProvider.IsSimulatedMode,
                SimulationSpeed = _timeProvider.SimulationSpeed,
                SimulationSpeedLabel = speedLabel,
                CurrentTime = _timeProvider.GetCurrentTime().ToString("HH:mm:ss"),
                RealTime = TimeOnly.FromDateTime(DateTime.Now).ToString("HH:mm:ss")
            });
        }

        [HttpPost("time")]
        public IActionResult SetTimeSettings([FromBody] SetTimeSettingsRequest request)
        {
            _timeProvider.SetSimulatedMode(request.IsSimulatedMode, request.SimulationSpeed);

            var speedLabel = _timeProvider.IsSimulatedMode
                ? $"1 min = {_timeProvider.SimulationSpeed} min (x{_timeProvider.SimulationSpeed})"
                : "Real-time";

            return Ok(new TimeSettingsResponse
            {
                IsSimulatedMode = _timeProvider.IsSimulatedMode,
                SimulationSpeed = _timeProvider.SimulationSpeed,
                SimulationSpeedLabel = speedLabel,
                CurrentTime = _timeProvider.GetCurrentTime().ToString("HH:mm:ss"),
                RealTime = TimeOnly.FromDateTime(DateTime.Now).ToString("HH:mm:ss")
            });
        }

        [HttpPost("time/reset")]
        public IActionResult ResetTimeSimulation()
        {
            _timeProvider.ResetSimulation();
            return Ok(new { message = "Time simulation reset to current time." });
        }
    }
}
