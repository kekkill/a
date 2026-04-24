using Api.Application.Interfaces;
using Api.Dtos.Common;
using Api.Dtos.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<EmployeeListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<EmployeeListItemDto>>> Search(
        [FromQuery] EmployeeSearchDto request,
        CancellationToken cancellationToken)
    {
        var response = await _employeeService.SearchAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDetailsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<EmployeeDetailsDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await _employeeService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmployeeDetailsDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<EmployeeDetailsDto>> Create(
        [FromBody] CreateEmployeeDto request,
        CancellationToken cancellationToken)
    {
        var response = await _employeeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDetailsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<EmployeeDetailsDto>> Update(
        int id,
        [FromBody] UpdateEmployeeDto request,
        CancellationToken cancellationToken)
    {
        var response = await _employeeService.UpdateAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _employeeService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:int}/avatar")]
    [RequestSizeLimit(2 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UploadAvatar(
        int id,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return BadRequest("Avatar file is required.");
        }

        await using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream, cancellationToken);

        await _employeeService.UploadAvatarAsync(
            id,
            memoryStream.ToArray(),
            file.FileName,
            file.ContentType,
            cancellationToken);

        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("{id:int}/avatar")]
    public async Task<IActionResult> GetAvatar(int id, CancellationToken cancellationToken)
    {
        var (content, contentType) = await _employeeService.GetAvatarAsync(id, cancellationToken);
        return File(content, contentType);
    }
}