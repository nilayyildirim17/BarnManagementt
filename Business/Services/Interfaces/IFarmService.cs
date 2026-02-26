using Entities.DTOs.Common;
using Entities.DTOs.Farm;

namespace Business.Services.Interfaces;

public interface IFarmService
{
    Task<FarmResponseDto> CreateFarmAsync(int userId, FarmDto request);
    Task<PaginatedResponseDto<FarmResponseDto>> GetFarmsByUserAsync(int userId, FarmFilterDto filter);
    Task<FarmResponseDto> GetFarmByIdAsync(int userId, int farmId);
    Task<FarmResponseDto> UpdateFarmAsync(int userId, int farmId, FarmDto request);
    Task DeleteFarmAsync(int userId, int farmId);
}