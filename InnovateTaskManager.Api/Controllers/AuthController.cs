using Api.Application.Interfaces;
using Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            await _authService.Register(request);
            return Ok();
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
        {
            AuthResponse response = await _authService.Login(request);
            return Ok(response);
        }
        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            string? sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            string? userName = User.FindFirstValue("username");
            string? role = User.FindFirstValue(ClaimTypes.Role);

            MeResponse response = new MeResponse();
            response.UserId = sub;
            response.UserName = userName;
            response.Role = role;

            return Ok(response);
        }

        public class MeResponse
        {
            public string? UserId { get; set; }
            public string? UserName { get; set; }
            public string? Role { get; set; }
        }
    }
}