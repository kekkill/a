using Api.Application.Interfaces;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.Exceptions;
using Api.Dtos;
using Moq;

namespace Tests;

public class ProcessServiceTests
{
    private readonly Mock<IProcessRepository> _processes = new();
    private readonly Mock<IUserRepository> _users = new();

    private ProcessService CreateSut()
        => new(_processes.Object, _users.Object);


    [Fact]
    public async Task Create_NonAdmin_ThrowsForbiddenException()
    {
        var sut = CreateSut();
        var manager = BuildUser(2, "manager", UserRoles.Manager);

        _users.Setup(x => x.GetById(manager.Id))
            .ReturnsAsync(manager);

        var ex = await Assert.ThrowsAsync<ForbiddenException>(() =>
            sut.Create(manager.Id, new CreateProcessRequest
            {
                Name = "Release 1",
                Description = "Desc"
            }));

        Assert.Equal("Only admin can manage processes.", ex.Message);
    }

    [Fact]
    public async Task Create_Admin_CreatesProcessAndReturnsMappedResponse()
    {
        var sut = CreateSut();
        var admin = BuildUser(1, "admin", UserRoles.Admin);
        ProcessItem? added = null;

        _users.Setup(x => x.GetById(admin.Id))
            .ReturnsAsync(admin);

        _processes.Setup(x => x.NameExists("Release 1", null))
            .ReturnsAsync(false);

        _processes.Setup(x => x.Add(It.IsAny<ProcessItem>()))
            .Callback<ProcessItem>(p =>
            {
                added = p;
                p.Id = 100;
            })
            .Returns(Task.CompletedTask);

        _processes.Setup(x => x.SaveChanges())
            .Returns(Task.CompletedTask);

        _processes.Setup(x => x.GetByIdWithTasksAndDetails(100))
            .ReturnsAsync(new ProcessItem
            {
                Id = 100,
                OwnerUserId = admin.Id,
                OwnerUser = admin,
                Name = "Release 1",
                Description = "Desc",
                CreatedAt = DateTime.UtcNow,
                Tasks = new List<TaskItem>()
            });

        var result = await sut.Create(admin.Id, new CreateProcessRequest
        {
            Name = "  Release 1  ",
            Description = "  Desc  "
        });

        Assert.NotNull(added);
        Assert.Equal(admin.Id, added!.OwnerUserId);
        Assert.Equal("Release 1", added.Name);
        Assert.Equal("Desc", added.Description);

        Assert.Equal(100, result.Id);
        Assert.Equal("Release 1", result.Name);
        Assert.Equal("Desc", result.Description);
        Assert.Empty(result.Tasks);

        _processes.Verify(x => x.SaveChanges(), Times.Once);
    }

    [Fact]
    public async Task Update_DuplicateName_ThrowsValidationException()
    {
        var sut = CreateSut();
        var admin = BuildUser(1, "admin", UserRoles.Admin);

        var process = new ProcessItem
        {
            Id = 10,
            Name = "Old name",
            Description = "Old desc"
        };

        _users.Setup(x => x.GetById(admin.Id))
            .ReturnsAsync(admin);

        _processes.Setup(x => x.GetById(10))
            .ReturnsAsync(process);

        _processes.Setup(x => x.NameExists("New name", 10))
            .ReturnsAsync(true);

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            sut.Update(admin.Id, 10, new UpdateProcessRequest
            {
                Name = "  New name  ",
                Description = "Desc"
            }));

        Assert.Equal("Process with this name already exists.", ex.Message);
    }

    [Fact]
    public async Task Delete_NotFound_ThrowsNotFoundException()
    {
        var sut = CreateSut();
        var admin = BuildUser(1, "admin", UserRoles.Admin);

        _users.Setup(x => x.GetById(admin.Id))
            .ReturnsAsync(admin);

        _processes.Setup(x => x.GetById(999))
            .ReturnsAsync((ProcessItem?)null);

        var ex = await Assert.ThrowsAsync<NotFoundException>(() =>
            sut.Delete(admin.Id, 999));

        Assert.Equal("Process not found.", ex.Message);
    }

    private static User BuildUser(int id, string userName, string role)
        => new()
        {
            Id = id,
            UserName = userName,
            Role = role,
            PasswordHash = "hash"
        };
}