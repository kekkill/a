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
    public async Task<ActionResult<PagedResultDto<TaskListItemDto>>> Search(
        string? search = null,
        int? employeeId = null,
        int? status = null,
        int? priority = null,
        DateTime? dueDateFrom = null,
        DateTime? dueDateTo = null,
        string? sortBy = "dueDate",
        bool sortDescending = false,
        int page = 1,
        int pageSize = 10)
    {
        var request = new TaskSearchDto
        {
            Search = search,
            EmployeeId = employeeId,
            Status = status,
            Priority = priority,
            DueDateFrom = dueDateFrom,
            DueDateTo = dueDateTo,
            SortBy = sortBy,
            SortDescending = sortDescending,
            Page = page,
            PageSize = pageSize
        };

        var response = await _taskService.SearchAsync(request);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskDetailsDto>> GetById(int id)
    {
        var response = await _taskService.GetByIdAsync(id);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<TaskDetailsDto>> Create(CreateTaskDto request)
    {
        var response = await _taskService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskDetailsDto>> Update(int id, UpdateTaskDto request)
    {
        var response = await _taskService.UpdateAsync(id, request);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _taskService.DeleteAsync(id);
        return NoContent();
    }
}