using Business.Services.Concrete;
using Data.Repositories.Interfaces;
using Entities.DTOs.Farm;
using Entities.Exceptions;
using Entities.Models;
using FluentAssertions;
using Moq;

namespace Tests;

public class FarmServiceTests
{
    private readonly Mock<IFarmRepository> _farmRepoMock;
    private readonly FarmService _farmService;

    public FarmServiceTests()
    {
        _farmRepoMock = new Mock<IFarmRepository>();
        _farmService = new FarmService(_farmRepoMock.Object);
    }

    [Fact]
    public async Task CreateFarm_ValidRequest_ReturnsFarm()
    {
        // Arrange
        _farmRepoMock.Setup(x => x.AddAsync(It.IsAny<Farm>())).Returns(Task.CompletedTask);
        _farmRepoMock.Setup(x => x.SaveAsync()).Returns(Task.CompletedTask);

        var request = new FarmDto { Name = "Test Çiftlik" };

        // Act
        var result = await _farmService.CreateFarmAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Test Çiftlik");
    }

    [Fact]
    public async Task GetFarmById_FarmNotFound_ThrowsException()
    {
        // Arrange
        _farmRepoMock.Setup(x => x.GetFarmWithAnimalsAsync(1)).ReturnsAsync((Farm?)null);

        // Act
        var act = async () => await _farmService.GetFarmByIdAsync(1, 1);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Çiftlik bulunamadı.");
    }

    [Fact]
    public async Task UpdateFarm_FarmNotFound_ThrowsException()
    {
        // Arrange
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((Farm?)null);

        var request = new FarmDto { Name = "Yeni İsim" };

        // Act
        var act = async () => await _farmService.UpdateFarmAsync(1, 1, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Çiftlik bulunamadı.");
    }

    [Fact]
    public async Task UpdateFarm_NotOwner_ThrowsException()
    {
        // Arrange
        var farm = new Farm { Id = 1, UserId = 2 };
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(farm);

        var request = new FarmDto { Name = "Yeni İsim" };

        // Act
        var act = async () => await _farmService.UpdateFarmAsync(1, 1, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Çiftlik bulunamadı.");
    }

    [Fact]
    public async Task DeleteFarm_FarmNotFound_ThrowsException()
    {
        // Arrange
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((Farm?)null);

        // Act
        var act = async () => await _farmService.DeleteFarmAsync(1, 1);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Çiftlik bulunamadı.");
    }

    [Fact]
    public async Task DeleteFarm_NotOwner_ThrowsException()
    {
        // Arrange
        var farm = new Farm { Id = 1, UserId = 2 }; 
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(farm);

        // Act
        var act = async () => await _farmService.DeleteFarmAsync(1, 1);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Çiftlik bulunamadı.");
    }
}