using Business.Services.Interfaces;
using Data.Repositories.Interfaces;
using Entities.DTOs.User;
using Entities.Exceptions;

namespace Business.Services.Concrete;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponseDto> GetUserByIdAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw NotFoundException.User();

        return new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Balance = user.Balance,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<UserResponseDto> UpdateUserAsync(int userId, UserDto request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw NotFoundException.User();

        user.Username = request.Username;
        user.Email = request.Email;

        _userRepository.Update(user);
        await _userRepository.SaveAsync();

        return new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Balance = user.Balance,
            CreatedAt = user.CreatedAt
        };
    }
}