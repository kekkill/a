using Api.Domain.Entities;

namespace Api.Application.Interfaces;

public interface IProcessRepository
{
    Task<List<ProcessItem>> GetAllWithTasksAndDetails();
    Task<List<ProcessItem>> GetAllWithTasksAndDetailsForWorker(int workerUserId);

    Task<ProcessItem?> GetById(int id);
    Task<ProcessItem?> GetByIdWithTasksAndDetails(int id);
    Task<bool> Exists(int id);
    Task<bool> NameExists(string name, int? excludedId);
    Task Add(ProcessItem process);
    void Remove(ProcessItem process);
    Task SaveChanges();
}