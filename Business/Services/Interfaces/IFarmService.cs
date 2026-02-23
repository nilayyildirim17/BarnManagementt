using Entities.DTOs.Farm;

namespace Business.Services.Interfaces;

public interface IFarmService
{
    Task<FarmResponseDto> CreateFarmAsync(int userId, CreateFarmDto request);
    Task<FarmResponseDto> GetFarmByUserIdAsync(int userId);
    Task<FarmResponseDto> UpdateFarmAsync(int userId, CreateFarmDto request);
}