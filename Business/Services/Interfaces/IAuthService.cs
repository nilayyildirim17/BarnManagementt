using BarnManagement.Entities.DTOs.Auth;
using Entities.DTOs.Auth;

namespace Business.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
}