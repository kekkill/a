using Api.Dtos;

namespace Api.Application.Interfaces
{
    public interface IPriorityService
    {
        Task<List<PriorityResponse>> GetAll();

        Task<PriorityResponse> Create(CreatePriorityRequest request);
    }
}