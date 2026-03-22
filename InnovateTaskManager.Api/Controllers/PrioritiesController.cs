using Api.Application.Interfaces;
using Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/priorities")]
    [Authorize]
    public class PrioritiesController : ControllerBase
    {
        private readonly IPriorityService _priorityService;

        public PrioritiesController(IPriorityService priorityService)
        {
            _priorityService = priorityService;
        }

        [HttpGet]
        public async Task<ActionResult<List<PriorityResponse>>> GetAll()
        {
            List<PriorityResponse> priorities = await _priorityService.GetAll();
            return Ok(priorities);
        }

        [HttpPost]
        public async Task<ActionResult<PriorityResponse>> Create(CreatePriorityRequest request)
        {
            PriorityResponse created = await _priorityService.Create(request);
            return Ok(created);
        }
    }
}