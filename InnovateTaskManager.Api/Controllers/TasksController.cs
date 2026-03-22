using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Api.Application.Interfaces;
using Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        private int GetUserId()
        {
            string? sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrWhiteSpace(sub))
            {
                throw new UnauthorizedAccessException();
            }

            int userId;
            bool parsed = int.TryParse(sub, out userId);
            if (!parsed)
            {
                throw new UnauthorizedAccessException();
            }

            return userId;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyTasks()
        {
            int userId = GetUserId();
            List<TaskResponse> tasks = await _taskService.GetMyTasks(userId);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskRequest request)
        {
            int userId = GetUserId();
            TaskResponse created = await _taskService.Create(userId, request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            int userId = GetUserId();
            TaskResponse task = await _taskService.GetById(userId, id);
            return Ok(task);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateTaskRequest request)
        {
            int userId = GetUserId();
            await _taskService.Update(userId, id, request);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = GetUserId();
            await _taskService.Delete(userId, id);
            return NoContent();
        }
    }
}