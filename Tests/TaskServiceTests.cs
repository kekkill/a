using Api.Application.Interfaces;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.Exceptions;
using Api.Dtos;
using Moq;

namespace Tests;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _tasks = new();
    private readonly Mock<IProcessRepository> _processes = new();
    private readonly Mock<IPriorityRepository> _priorities = new();
    private readonly Mock<IUserRepository> _users = new();

    private TaskService CreateSut()
        => new(_tasks.Object, _processes.Object, _priorities.Object, _users.Object);

    [Fact]
    public async Task GetMyTasks_Worker_UsesAssignedRepositoryAndMapsResult()
    {
        var sut = CreateSut();
        var worker = BuildUser(10, "worker", UserRoles.Worker);
        var creator = BuildUser(20, "manager", UserRoles.Manager);

        var task = BuildTask(1, "Task 1", creator, worker);

        _users.Setup(x => x.GetById(worker.Id))
            .ReturnsAsync(worker);

        _tasks.Setup(x => x.GetAssignedToUserWithDetails(worker.Id))
            .ReturnsAsync(new List<TaskItem> { task });

        var result = await sut.GetMyTasks(worker.Id);

        Assert.Single(result);
        Assert.Equal("Task 1", result[0].Title);
        Assert.Equal(worker.Id, result[0].AssignedToUserId);
        Assert.Equal("worker", result[0].AssignedToUserName);

        _tasks.Verify(x => x.GetAssignedToUserWithDetails(worker.Id), Times.Once);
        _tasks.Verify(x => x.GetAllWithDetails(), Times.Never);
    }

    [Fact]
    public async Task GetMyTasks_Manager_UsesAllTasksRepository()
    {
        var sut = CreateSut();
        var manager = BuildUser(1, "manager", UserRoles.Manager);
        var worker = BuildUser(2, "worker", UserRoles.Worker);

        var task = BuildTask(1, "Task 1", manager, worker);

        _users.Setup(x => x.GetById(manager.Id))
            .ReturnsAsync(manager);

        _tasks.Setup(x => x.GetAllWithDetails())
            .ReturnsAsync(new List<TaskItem> { task });

        var result = await sut.GetMyTasks(manager.Id);

        Assert.Single(result);
        _tasks.Verify(x => x.GetAllWithDetails(), Times.Once);
        _tasks.Verify(x => x.GetAssignedToUserWithDetails(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Create_WorkerAssignsTaskToAnotherUser_ThrowsForbiddenException()
    {
        var sut = CreateSut();
        var worker = BuildUser(1, "worker", UserRoles.Worker);

        _users.Setup(x => x.GetById(worker.Id))
            .ReturnsAsync(worker);

        var ex = await Assert.ThrowsAsync<ForbiddenException>(() =>
            sut.Create(worker.Id, new CreateTaskRequest
            {
                Title = "Task 1",
                AssignedToUserId = 999
            }));

        Assert.Equal("Worker can assign tasks only to themselves.", ex.Message);
    }

    [Fact]
    public async Task Create_InvalidPriority_ThrowsValidationException()
    {
        var sut = CreateSut();
        var manager = BuildUser(1, "manager", UserRoles.Manager);

        _users.Setup(x => x.GetById(manager.Id))
            .ReturnsAsync(manager);

        _priorities.Setup(x => x.Exists(99))
            .ReturnsAsync(false);

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            sut.Create(manager.Id, new CreateTaskRequest
            {
                Title = "Task 1",
                PriorityId = 99
            }));

        Assert.Equal("Priority not found.", ex.Message);
    }

    [Fact]
    public async Task Create_ValidRequest_AddsTaskAndReturnsMappedResponse()
    {
        var sut = CreateSut();

        var manager = BuildUser(1, "manager", UserRoles.Manager);
        var worker = BuildUser(2, "worker", UserRoles.Worker);

        TaskItem? added = null;
        var dueDate = new DateTime(2025, 12, 31, 10, 0, 0, DateTimeKind.Utc);

        _users.Setup(x => x.GetById(manager.Id))
            .ReturnsAsync(manager);

        _users.Setup(x => x.GetById(worker.Id))
            .ReturnsAsync(worker);

        _priorities.Setup(x => x.Exists(5))
            .ReturnsAsync(true);

        _processes.Setup(x => x.Exists(7))
            .ReturnsAsync(true);

        _tasks.Setup(x => x.Add(It.IsAny<TaskItem>()))
            .Callback<TaskItem>(t =>
            {
                added = t;
                t.Id = 44;
            })
            .Returns(Task.CompletedTask);

        _tasks.Setup(x => x.SaveChanges())
            .Returns(Task.CompletedTask);

        _tasks.Setup(x => x.GetByIdWithDetails(44))
            .ReturnsAsync(new TaskItem
            {
                Id = 44,
                Title = "Task 1",
                Description = "Desc",
                Status = TaskItemStatus.New,
                PriorityId = 5,
                Priority = new PriorityItem { Id = 5, Name = "High", Level = 10 },
                ProcessId = 7,
                Process = new ProcessItem
                {
                    Id = 7,
                    Name = "Process 1",
                    OwnerUserId = manager.Id,
                    OwnerUser = manager
                },
                AssignedToUserId = worker.Id,
                AssignedToUser = worker,
                CreatedByUserId = manager.Id,
                CreatedByUser = manager,
                CreatedAt = DateTime.UtcNow,
                DueDate = dueDate
            });

        var result = await sut.Create(manager.Id, new CreateTaskRequest
        {
            Title = "  Task 1  ",
            Description = "  Desc  ",
            PriorityId = 5,
            ProcessId = 7,
            AssignedToUserId = worker.Id,
            DueDate = dueDate
        });

        Assert.NotNull(added);
        Assert.Equal("Task 1", added!.Title);
        Assert.Equal("Desc", added.Description);
        Assert.Equal(TaskItemStatus.New, added.Status);
        Assert.Equal(manager.Id, added.CreatedByUserId);
        Assert.Equal(worker.Id, added.AssignedToUserId);
        Assert.Equal(5, added.PriorityId);
        Assert.Equal(7, added.ProcessId);
        Assert.Equal(dueDate, added.DueDate);

        Assert.Equal(44, result.Id);
        Assert.Equal("Task 1", result.Title);
        Assert.Equal("New", result.Status);
        Assert.Equal("High", result.PriorityName);
        Assert.Equal("Process 1", result.ProcessName);
        Assert.Equal("worker", result.AssignedToUserName);
        Assert.Equal("manager", result.CreatedByUserName);
    }

    [Fact]
    public async Task GetById_WorkerCannotSeeForeignTask_ThrowsForbiddenException()
    {
        var sut = CreateSut();

        var worker = BuildUser(1, "worker", UserRoles.Worker);
        var manager = BuildUser(2, "manager", UserRoles.Manager);
        var otherWorker = BuildUser(3, "other", UserRoles.Worker);

        var task = BuildTask(10, "Foreign task", manager, otherWorker);

        _users.Setup(x => x.GetById(worker.Id))
            .ReturnsAsync(worker);

        _tasks.Setup(x => x.GetByIdWithDetails(task.Id))
            .ReturnsAsync(task);

        var ex = await Assert.ThrowsAsync<ForbiddenException>(() =>
            sut.GetById(worker.Id, task.Id));

        Assert.Equal("You do not have access to this task.", ex.Message);
    }

    [Fact]
    public async Task Update_InvalidStatus_ThrowsValidationException()
    {
        var sut = CreateSut();

        var manager = BuildUser(1, "manager", UserRoles.Manager);
        var worker = BuildUser(2, "worker", UserRoles.Worker);
        var task = BuildTask(10, "Task 1", manager, worker);

        _users.Setup(x => x.GetById(manager.Id))
            .ReturnsAsync(manager);

        _users.Setup(x => x.GetById(worker.Id))
            .ReturnsAsync(worker);

        _tasks.Setup(x => x.GetByIdWithDetails(task.Id))
            .ReturnsAsync(task);

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            sut.Update(manager.Id, task.Id, new UpdateTaskRequest
            {
                Title = "Updated task",
                Status = "WrongStatus"
            }));

        Assert.Equal("Invalid status.", ex.Message);
    }


    private static User BuildUser(int id, string userName, string role)
        => new()
        {
            Id = id,
            UserName = userName,
            Role = role,
            PasswordHash = "hash"
        };

    private static TaskItem BuildTask(int id, string title, User createdBy, User assignedTo)
        => new()
        {
            Id = id,
            Title = title,
            Description = "Task description",
            Status = TaskItemStatus.New,
            PriorityId = 5,
            Priority = new PriorityItem
            {
                Id = 5,
                Name = "High",
                Level = 10
            },
            ProcessId = 7,
            Process = new ProcessItem
            {
                Id = 7,
                Name = "Process 1",
                OwnerUserId = createdBy.Id,
                OwnerUser = createdBy
            },
            CreatedByUserId = createdBy.Id,
            CreatedByUser = createdBy,
            AssignedToUserId = assignedTo.Id,
            AssignedToUser = assignedTo,
            CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
}