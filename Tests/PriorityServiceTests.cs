using Api.Application.Interfaces;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Domain.Exceptions;
using Api.Dtos;
using Moq;

namespace Tests;

public class PriorityServiceTests
{
    private readonly Mock<IPriorityRepository> _priorities = new();

    private PriorityService CreateSut()
        => new(_priorities.Object);

    [Fact]
    public async Task GetAll_ReturnsMappedResponses()
    {
        var sut = CreateSut();

        _priorities.Setup(x => x.GetAll())
            .ReturnsAsync(new List<PriorityItem>
            {
                new() { Id = 1, Name = "Low", Level = 1 },
                new() { Id = 2, Name = "High", Level = 10 }
            });

        var result = await sut.GetAll();

        Assert.Equal(2, result.Count);
        Assert.Equal("Low", result[0].Name);
        Assert.Equal(1, result[0].Level);
        Assert.Equal("High", result[1].Name);
        Assert.Equal(10, result[1].Level);
    }

    [Fact]
    public async Task Create_ValidRequest_TrimsName_AddsPriorityAndReturnsResponse()
    {
        var sut = CreateSut();
        PriorityItem? added = null;

        _priorities.Setup(x => x.NameExists("High"))
            .ReturnsAsync(false);

        _priorities.Setup(x => x.Add(It.IsAny<PriorityItem>()))
            .Callback<PriorityItem>(p =>
            {
                added = p;
                p.Id = 10;
            })
            .Returns(Task.CompletedTask);

        _priorities.Setup(x => x.SaveChanges())
            .Returns(Task.CompletedTask);

        var result = await sut.Create(new CreatePriorityRequest
        {
            Name = "  High  ",
            Level = 5
        });

        Assert.NotNull(added);
        Assert.Equal("High", added!.Name);
        Assert.Equal(5, added.Level);

        Assert.Equal(10, result.Id);
        Assert.Equal("High", result.Name);
        Assert.Equal(5, result.Level);

        _priorities.Verify(x => x.SaveChanges(), Times.Once);
    }

    [Fact]
    public async Task Create_EmptyName_ThrowsValidationException()
    {
        var sut = CreateSut();

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            sut.Create(new CreatePriorityRequest
            {
                Name = "   ",
                Level = 5
            }));

        Assert.Equal("Priority name is required.", ex.Message);
    }

    [Fact]
    public async Task Create_DuplicateName_ThrowsValidationException()
    {
        var sut = CreateSut();

        _priorities.Setup(x => x.NameExists("High"))
            .ReturnsAsync(true);

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            sut.Create(new CreatePriorityRequest
            {
                Name = "High",
                Level = 5
            }));

        Assert.Equal("Priority with this name already exists.", ex.Message);
    }

    [Fact]
    public async Task Create_LevelLessOrEqualZero_ThrowsValidationException()
    {
        var sut = CreateSut();

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            sut.Create(new CreatePriorityRequest
            {
                Name = "High",
                Level = 0
            }));

        Assert.Equal("Priority level must be greater than 0.", ex.Message);
    }
}