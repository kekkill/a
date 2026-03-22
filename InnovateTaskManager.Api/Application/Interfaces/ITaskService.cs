using Api.Dtos;

namespace Api.Application.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskResponse>> GetMyTasks(int userId);
        Task<TaskResponse> Create(int userId, CreateTaskRequest request);
        Task<TaskResponse> GetById(int userId, int id);
        Task Update(int userId, int id, UpdateTaskRequest request);
        Task Delete(int userId, int id);
    }
}