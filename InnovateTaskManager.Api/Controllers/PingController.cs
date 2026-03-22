using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/ping")]
    public class PingController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            PingResponse response = new PingResponse();
            response.Message = "pong";
            response.ServerTimeUtc = DateTime.UtcNow;

            return Ok(response);
        }
    }

    public class PingResponse
    {
        public string Message { get; set; }
        public DateTime ServerTimeUtc { get; set; }

        public PingResponse()
        {
            Message = string.Empty;
        }
    }
}