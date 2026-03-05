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
        var existingUser = new User { Id = 99, Balance = 1000 };
        _userRepoMock.Setup(x => x.GetByIdAsync(99)).ReturnsAsync(existingUser);
        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((User?)null);

        var request = new AnimalDto { FarmId = 1, AnimalTypeId = 1 };

        // Act
        var act = async () => await _animalService.BuyAnimalAsync(1, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Kullanıcı bulunamadı.");
    }

    [Fact]
    public async Task BuyAnimal_AnimalTypeNotFound_ThrowsException()
    {
        // Arrange
        var user = new User { Id = 1, Balance = 1000 };
        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _animalTypeRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((AnimalType?)null);

        var request = new AnimalDto { FarmId = 1, AnimalTypeId = 1 };

        // Act
        var act = async () => await _animalService.BuyAnimalAsync(1, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Hayvan türü bulunamadı.");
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
        result.Price.Should().Be(200);
        result.RemainingBalance.Should().Be(800);
    }

    [Fact]
    public async Task BuyAnimal_NoCustomName_UsesAnimalTypeName()
    {
        // Arrange
        var user = new User { Id = 1, Balance = 1000 };
        var animalType = new AnimalType { Id = 1, Name = "Tavuk", Price = 50, LifetimeInYears = 3, ProductionIntervalInMinutes = 1 };
        var farm = new Farm { Id = 1, UserId = 1 };

        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _animalTypeRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(animalType);
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(farm);
        _animalRepoMock.Setup(x => x.AddAsync(It.IsAny<Animal>())).Returns(Task.CompletedTask);
        _animalRepoMock.Setup(x => x.SaveAsync()).Returns(Task.CompletedTask);

        var request = new AnimalDto { FarmId = 1, AnimalTypeId = 1 };

        // Act
        var result = await _animalService.BuyAnimalAsync(1, request);

        // Assert
        result.Name.Should().Be("Tavuk");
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
        result.RemainingBalance.Should().Be(600);
        result.IsAlive.Should().BeFalse();
    }

    [Fact]
    public async Task SellAnimal_AnimalNotFound_ThrowsException()
    {
        // Arrange
        _animalRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((Animal?)null);

        // Act
        var act = async () => await _animalService.SellAnimalAsync(1, 1);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Hayvan bulunamadı.");
    }

    [Fact]
    public async Task SellAnimal_NotOwner_ThrowsException()
    {
        // Arrange
        var animal = new Animal { Id = 1, Price = 200, FarmId = 1 };
        var farm = new Farm { Id = 1, UserId = 2 };

        _animalRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(animal);
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(farm);

        // Act
        var act = async () => await _animalService.SellAnimalAsync(1, 1);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("Bu hayvan size ait değil.");
    }

    [Fact]
    public async Task GetAnimals_ReturnsOnlyAliveAnimals()
    {
        // Arrange
        var farms = new List<Farm> { new Farm { Id = 1, UserId = 1 } };
        var animals = new List<Animal>
        {
            new Animal { Id = 1, Name = "Sarıkız", IsAlive = true, FarmId = 1 },
            new Animal { Id = 2, Name = "Karakız", IsAlive = false, FarmId = 1 },
            new Animal { Id = 3, Name = "Benekli", IsAlive = true, FarmId = 1 }
        };

        _farmRepoMock.Setup(x => x.GetFarmsByUserIdAsync(1)).ReturnsAsync(farms);
        _animalRepoMock.Setup(x => x.GetAllAnimalsByFarmIdAsync(1)).ReturnsAsync(animals);

        var filter = new AnimalFilterDto();

        // Act
        var result = await _animalService.GetAnimalsByUserAsync(1, filter);

        // Assert
        result.Should().NotBeNull();
        result.TotalCount.Should().Be(2);
        result.Items.Should().OnlyContain(a => a.IsAlive);
    }

    [Fact]
    public async Task GetAnimals_FilterByName_ReturnsFilteredAnimals()
    {
        // Arrange
        var farms = new List<Farm> { new Farm { Id = 1, UserId = 1 } };
        var animals = new List<Animal>
        {
            new Animal { Id = 1, Name = "Sarıkız", IsAlive = true, FarmId = 1 },
            new Animal { Id = 2, Name = "Karakız", IsAlive = true, FarmId = 1 },
            new Animal { Id = 3, Name = "Benekli", IsAlive = true, FarmId = 1 }
        };

        _farmRepoMock.Setup(x => x.GetFarmsByUserIdAsync(1)).ReturnsAsync(farms);
        _animalRepoMock.Setup(x => x.GetAllAnimalsByFarmIdAsync(1)).ReturnsAsync(animals);

        var filter = new AnimalFilterDto { Name = "kız" };

        // Act
        var result = await _animalService.GetAnimalsByUserAsync(1, filter);

        // Assert
        result.TotalCount.Should().Be(2);
        result.Items.Should().AllSatisfy(a => a.Name.ToLower().Should().Contain("kız"));
    }

    [Fact]
    public async Task GetAnimals_FilterByMinPrice_ReturnsFilteredAnimals()
    {
        // Arrange
        var farms = new List<Farm> { new Farm { Id = 1, UserId = 1 } };
        var animals = new List<Animal>
        {
            new Animal { Id = 1, Name = "Sarıkız", IsAlive = true, Price = 100, FarmId = 1 },
            new Animal { Id = 2, Name = "Karakız", IsAlive = true, Price = 200, FarmId = 1 },
            new Animal { Id = 3, Name = "Benekli", IsAlive = true, Price = 300, FarmId = 1 }
        };

        _farmRepoMock.Setup(x => x.GetFarmsByUserIdAsync(1)).ReturnsAsync(farms);
        _animalRepoMock.Setup(x => x.GetAllAnimalsByFarmIdAsync(1)).ReturnsAsync(animals);

        var filter = new AnimalFilterDto { MinPrice = 200 };

        // Act
        var result = await _animalService.GetAnimalsByUserAsync(1, filter);

        // Assert
        result.TotalCount.Should().Be(2);
        result.Items.Should().OnlyContain(a => a.Price >= 200);
    }

    [Fact]
    public async Task GetAnimals_Pagination_ReturnsCorrectPage()
    {
        // Arrange
        var farms = new List<Farm> { new Farm { Id = 1, UserId = 1 } };
        var animals = Enumerable.Range(1, 15).Select(i => new Animal
        {
            Id = i,
            Name = $"Hayvan{i}",
            IsAlive = true,
            FarmId = 1
        }).ToList();

        _farmRepoMock.Setup(x => x.GetFarmsByUserIdAsync(1)).ReturnsAsync(farms);
        _animalRepoMock.Setup(x => x.GetAllAnimalsByFarmIdAsync(1)).ReturnsAsync(animals);

        var filter = new AnimalFilterDto { PageNumber = 2, PageSize = 5 };

        // Act
        var result = await _animalService.GetAnimalsByUserAsync(1, filter);

        // Assert
        result.TotalCount.Should().Be(15);
        result.Items.Count.Should().Be(5);
        result.PageNumber.Should().Be(2);
        result.TotalPages.Should().Be(3);
        result.HasNextPage.Should().BeTrue();
        result.HasPreviousPage.Should().BeTrue();
    }
}