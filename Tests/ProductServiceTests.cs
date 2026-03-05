using Business.Services.Concrete;
using Data.Repositories.Interfaces;
using Entities.DTOs.Product;
using Entities.Exceptions;
using Entities.Models;
using FluentAssertions;
using Moq;

namespace Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepoMock;
    private readonly Mock<IAnimalRepository> _animalRepoMock;
    private readonly Mock<IFarmRepository> _farmRepoMock;
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _productRepoMock = new Mock<IProductRepository>();
        _animalRepoMock = new Mock<IAnimalRepository>();
        _farmRepoMock = new Mock<IFarmRepository>();
        _userRepoMock = new Mock<IUserRepository>();

        _productService = new ProductService(
            _productRepoMock.Object,
            _animalRepoMock.Object,
            _farmRepoMock.Object,
            _userRepoMock.Object);
    }

    [Fact]
    public async Task SellProduct_UserNotFound_ThrowsException()
    {
        // Arrange
        var user = new User
        {
            Id = 99,
            Username = "testuser",
            Email = "test@test.com",
            Balance = 500
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(99)).ReturnsAsync(user);
        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((User?)null);

        var request = new ProductDto { AnimalId = 1, Quantity = 1 };

        // Act 
        var act = async () => await _productService.SellProductAsync(1, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Kullanıcı bulunamadı.");
    }
    
    [Fact]
    public async Task SellProduct_ProductNotFound_ThrowsException()
    {
        // Arrange
        var user = new User { Id = 1, Balance = 500 };

        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _productRepoMock.Setup(x => x.GetProductsByAnimalIdAsync(1))
            .ReturnsAsync(new List<Product>());

        var request = new ProductDto { AnimalId = 1, Quantity = 1 };

        // Act
        var act = async () => await _productService.SellProductAsync(1, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Bu hayvana ait ürün bulunamadı.");
    }

    [Fact]
    public async Task SellProduct_InsufficientQuantity_ThrowsException()
    {
        // Arrange
        var user = new User { Id = 1, Balance = 500 };
        var products = new List<Product>
        {
            new Product { Id = 1, AnimalId = 1, Quantity = 2, SalePrice = 10 }
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _productRepoMock.Setup(x => x.GetProductsByAnimalIdAsync(1)).ReturnsAsync(products);

        var request = new ProductDto { AnimalId = 1, Quantity = 5 };

        // Act
        var act = async () => await _productService.SellProductAsync(1, request);

        // Assert
        await act.Should().ThrowAsync<BadRequestException>()
            .WithMessage("Yeterli ürün yok. Mevcut: 2");
    }

    [Fact]
    public async Task SellProduct_ValidRequest_IncreasesBalance()
    {
        // Arrange
        var user = new User { Id = 1, Balance = 500 };
        var animal = new Animal { Id = 1, FarmId = 1 };
        var farm = new Farm { Id = 1, UserId = 1 };
        var products = new List<Product>
        {
            new Product { Id = 1, AnimalId = 1, Quantity = 5, SalePrice = 10, Name = "İnek Ürünü" }
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _animalRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(animal);
        _farmRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(farm);
        _productRepoMock.Setup(x => x.SaveAsync()).Returns(Task.CompletedTask);
        _productRepoMock.Setup(x => x.ResetSequenceAsync()).Returns(Task.CompletedTask);

        _productRepoMock.SetupSequence(x => x.GetProductsByAnimalIdAsync(1))
            .ReturnsAsync(products)
            .ReturnsAsync(new List<Product>());

        var request = new ProductDto { AnimalId = 1, Quantity = 3 };

        // Act
        var result = await _productService.SellProductAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        user.Balance.Should().Be(530); // 500 + (10 * 3) = 530
    }
}