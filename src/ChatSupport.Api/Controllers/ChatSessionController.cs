using ChatSupport.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChatSupport.Api.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatSessionController : ControllerBase
    {
        private readonly IQueueService _queueService;

        public ChatSessionController(IQueueService queueService)
        {
            _queueService = queueService;
        }

        [HttpPost("session")]
        public async Task<IActionResult> CreateSession()
        {
            var response = await _queueService.CreateSessionAsync();

            if (!response.Success)
            {
                return StatusCode(503, response);
            }

            return Ok(response);
        }

        [HttpGet("session/{id}/poll")]
        public async Task<IActionResult> PollSession(Guid id)
        {
            var response = await _queueService.PollSessionAsync(id);

            if (response == null)
            {
                return NotFound(new { message = "Session not found." });
            }

            return Ok(response);
        }

        [HttpDelete("session/{id}")]
        public async Task<IActionResult> EndSession(Guid id)
        {
            var success = await _queueService.EndSessionAsync(id);

            if (!success)
            {
                return NotFound(new { message = "Session not found." });
            }

            return Ok(new { message = "Session ended successfully." });
        }

        [HttpGet("session/{id}")]
        public async Task<IActionResult> GetSession(Guid id)
        {
            var session = await _queueService.GetSessionAsync(id);

            if (session == null)
            {
                return NotFound(new { message = "Session not found." });
            }

            return Ok(session);
        }
    }
}
