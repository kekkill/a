using Api.Application.Interfaces;
using Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("workers")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<UserLookupResponse>>> GetWorkers()
    {
        List<UserLookupResponse> response = await _userService.GetWorkers();
        return Ok(response);
    }
}