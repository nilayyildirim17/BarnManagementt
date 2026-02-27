using Business.Services.Concrete;
using Data.Repositories.Interfaces;
using Entities.DTOs.Animal;
using Entities.Exceptions;
using Entities.Models;
using FluentAssertions;
using Moq;

namespace Tests;

public class AnimalServiceTests
{
    private readonly Mock<IAnimalRepository> _animalRepoMock;
    private readonly Mock<IFarmRepository> _farmRepoMock;
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IAnimalTypeRepository> _animalTypeRepoMock;
    private readonly AnimalService _animalService;

    public AnimalServiceTests()
    {
        _animalRepoMock = new Mock<IAnimalRepository>();
        _farmRepoMock = new Mock<IFarmRepository>();
        _userRepoMock = new Mock<IUserRepository>();
        _animalTypeRepoMock = new Mock<IAnimalTypeRepository>();

        _animalService = new AnimalService(
            _animalRepoMock.Object,
            _farmRepoMock.Object,
            _userRepoMock.Object,
            _animalTypeRepoMock.Object);
    }

    [Fact]
    public async Task BuyAnimal_InsufficientBalance_ThrowsException()
    {
        // Arrange
        var user = new User { Id = 1, Balance = 50 };
        var animalType = new AnimalType { Id = 1, Price = 200 };
        var farm = new Farm { Id = 1, UserId = 1 };

        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _animalTypeRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(animalType);
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(farm);

        var request = new AnimalDto { FarmId = 1, AnimalTypeId = 1 };

        // Act
        var act = async () => await _animalService.BuyAnimalAsync(1, request);

        // Assert
        await act.Should().ThrowAsync<BadRequestException>()
            .WithMessage("Yetersiz bakiye.");
    }

    [Fact]
    public async Task BuyAnimal_UserNotFound_ThrowsException()
    {
        // Arrange
        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((User?)null);

        var request = new AnimalDto { FarmId = 1, AnimalTypeId = 1 };

        // Act
        var act = async () => await _animalService.BuyAnimalAsync(1, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Kullanıcı bulunamadı.");
    }

    [Fact]
    public async Task BuyAnimal_FarmNotFound_ThrowsException()
    {
        // Arrange
        var user = new User { Id = 1, Balance = 1000 };
        var animalType = new AnimalType { Id = 1, Price = 200 };

        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _animalTypeRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(animalType);
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((Farm?)null);

        var request = new AnimalDto { FarmId = 1, AnimalTypeId = 1 };

        // Act
        var act = async () => await _animalService.BuyAnimalAsync(1, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Çiftlik bulunamadı.");
    }

    [Fact]
    public async Task BuyAnimal_ValidRequest_ReturnsAnimalResponseDto()
    {
        // Arrange
        var user = new User { Id = 1, Balance = 1000 };
        var animalType = new AnimalType
        {
            Id = 1,
            Name = "İnek",
            Price = 200,
            LifetimeInYears = 10,
            ProductionIntervalInMinutes = 2
        };
        var farm = new Farm { Id = 1, UserId = 1 };

        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _animalTypeRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(animalType);
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(farm);
        _animalRepoMock.Setup(x => x.AddAsync(It.IsAny<Animal>())).Returns(Task.CompletedTask);
        _animalRepoMock.Setup(x => x.SaveAsync()).Returns(Task.CompletedTask);

        var request = new AnimalDto { FarmId = 1, AnimalTypeId = 1, CustomName = "Sarıkız" };

        // Act
        var result = await _animalService.BuyAnimalAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Sarıkız");
        result.Type.Should().Be("İnek");
    }

    [Fact]
    public async Task SellAnimal_ValidRequest_IncreasesBalance()
    {
        // Arrange
        var animal = new Animal { Id = 1, Price = 200, FarmId = 1, IsAlive = true };
        var farm = new Farm { Id = 1, UserId = 1 };
        var user = new User { Id = 1, Balance = 500 };

        _animalRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(animal);
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(farm);
        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _animalRepoMock.Setup(x => x.SaveAsync()).Returns(Task.CompletedTask);
        _animalRepoMock.Setup(x => x.ResetSequenceAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _animalService.SellAnimalAsync(1, 1);

        // Assert
        result.Should().NotBeNull();
        result.RemainingBalance.Should().Be(600); // 500 + (200 / 2) = 600
    }
}