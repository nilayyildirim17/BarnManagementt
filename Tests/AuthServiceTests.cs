using Business.Services.Concrete;
using Data.Repositories.Interfaces;
using Entities.DTOs.Auth;
using Entities.Exceptions;
using Entities.Models;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Tests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IConfiguration> _configMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _configMock = new Mock<IConfiguration>();

        _configMock.Setup(x => x["Jwt:Key"]).Returns("super_secret_key_12345678901234567890");
        _configMock.Setup(x => x["Jwt:Issuer"]).Returns("BarnManagementAPI");
        _configMock.Setup(x => x["Jwt:Audience"]).Returns("BarnManagementClient");

        _authService = new AuthService(_userRepoMock.Object, _configMock.Object);
    }

    [Fact]
    public async Task Register_EmailAlreadyExists_ThrowsException()
    {
        // Arrange
        var existingUser = new User { Id = 1, Email = "test@test.com" };
        _userRepoMock.Setup(x => x.GetByEmailAsync("test@test.com")).ReturnsAsync(existingUser);

        var request = new RegisterDto
        {
            Username = "test",
            Email = "test@test.com",
            Password = "123456"
        };

        // Act
        var act = async () => await _authService.RegisterAsync(request);

        // Assert
        await act.Should().ThrowAsync<BadRequestException>()
            .WithMessage("Bu email zaten kayıtlı.");
    }

    [Fact]
    public async Task Register_ValidRequest_ReturnsToken()
    {
        // Arrange
        _userRepoMock.Setup(x => x.GetByEmailAsync("test@test.com")).ReturnsAsync((User?)null);
        _userRepoMock.Setup(x => x.AddAsync(It.IsAny<User>())).Returns(Task.CompletedTask);
        _userRepoMock.Setup(x => x.SaveAsync()).Returns(Task.CompletedTask);

        var request = new RegisterDto
        {
            Username = "test",
            Email = "test@test.com",
            Password = "123456"
        };

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().NotBeNullOrEmpty();
        result.Username.Should().Be("test");
    }

    [Fact]
    public async Task Login_InvalidCredentials_ThrowsException()
    {
        // Arrange
        _userRepoMock.Setup(x => x.GetByEmailAsync("test@test.com")).ReturnsAsync((User?)null);

        var request = new LoginDto
        {
            Email = "test@test.com",
            Password = "wrongpassword"
        };

        // Act
        var act = async () => await _authService.LoginAsync(request);

        // Assert
        await act.Should().ThrowAsync<BadRequestException>()
            .WithMessage("Email veya şifre hatalı.");
    }

    [Fact]
    public async Task Login_ValidRequest_ReturnsToken()
    {
        // Arrange
        var user = new User
        {
            Id = 1,
            Username = "test",
            Email = "test@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            Balance = 1000
        };

        _userRepoMock.Setup(x => x.GetByEmailAsync("test@test.com")).ReturnsAsync(user);

        var request = new LoginDto
        {
            Email = "test@test.com",
            Password = "123456"
        };

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().NotBeNullOrEmpty();
        result.Username.Should().Be("test");
    }
}