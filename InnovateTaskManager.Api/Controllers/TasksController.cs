using Api.Application.Interfaces;
using Api.Dtos.Common;
using Api.Dtos.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TaskListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<TaskListItemDto>>> Search(
        [FromQuery] TaskSearchDto request,
        CancellationToken cancellationToken)
    {
        var response = await _taskService.SearchAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskDetailsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TaskDetailsDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await _taskService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskDetailsDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<TaskDetailsDto>> Create(
        [FromBody] CreateTaskDto request,
        CancellationToken cancellationToken)
    {
        var response = await _taskService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskDetailsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TaskDetailsDto>> Update(
        int id,
        [FromBody] UpdateTaskDto request,
        CancellationToken cancellationToken)
    {
        var response = await _taskService.UpdateAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _taskService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}