using Business.Services.Concrete;
using Data.Repositories.Interfaces;
using Entities.DTOs.User;
using Entities.Exceptions;
using Entities.Models;
using FluentAssertions;
using Moq;

namespace Tests;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _userService = new UserService(_userRepoMock.Object);
    }

    [Fact]
    public async Task GetUser_UserNotFound_ThrowsException()
    {
        // Arrange
        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((User?)null);

        // Act
        var act = async () => await _userService.GetUserByIdAsync(1);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Kullanıcı bulunamadı.");
    }

    [Fact]
    public async Task GetUser_ValidRequest_ReturnsUser()
    {
        // Arrange
        var user = new User
        {
            Id = 1,
            Username = "test",
            Email = "test@test.com",
            Balance = 1000
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.Username.Should().Be("test");
        result.Email.Should().Be("test@test.com");
    }

    [Fact]
    public async Task UpdateUser_UserNotFound_ThrowsException()
    {
        // Arrange
        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((User?)null);

        var request = new UserDto { Username = "yeni", Email = "yeni@test.com" };

        // Act
        var act = async () => await _userService.UpdateUserAsync(1, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Kullanıcı bulunamadı.");
    }

    [Fact]
    public async Task UpdateUser_ValidRequest_ReturnsUpdatedUser()
    {
        // Arrange
        var user = new User
        {
            Id = 1,
            Username = "eski",
            Email = "eski@test.com",
            Balance = 1000
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);
        _userRepoMock.Setup(x => x.SaveAsync()).Returns(Task.CompletedTask);

        var request = new UserDto { Username = "yeni", Email = "yeni@test.com" };

        // Act
        var result = await _userService.UpdateUserAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result.Username.Should().Be("yeni");
        result.Email.Should().Be("yeni@test.com");
    }
}