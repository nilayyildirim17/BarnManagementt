using Entities.DTOs.User;

namespace Business.Services.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> GetUserByIdAsync(int userId);
    Task<UserResponseDto> UpdateUserAsync(int userId, UpdateUserDto request);
}