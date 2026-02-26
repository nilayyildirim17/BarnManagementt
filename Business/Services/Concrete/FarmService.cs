using Business.Services.Interfaces;
using Data.Repositories.Interfaces;
using Entities.DTOs.Common;
using Entities.DTOs.Farm;
using Entities.Models;

namespace Business.Services.Concrete;

public class FarmService : IFarmService
{
    private readonly IFarmRepository _farmRepository;

    public FarmService(IFarmRepository farmRepository)
    {
        _farmRepository = farmRepository;
    }

    public async Task<FarmResponseDto> CreateFarmAsync(int userId, FarmDto request)
    {
        var farm = new Farm
        {
            Name = request.Name,
            UserId = userId
        };

        await _farmRepository.AddAsync(farm);
        await _farmRepository.SaveAsync();

        return new FarmResponseDto
        {
            Id = farm.Id,
            Name = farm.Name,
            AnimalCount = 0,
            CreatedAt = farm.CreatedAt
        };
    }

    public async Task<PaginatedResponseDto<FarmResponseDto>> GetFarmsByUserAsync(int userId, FarmFilterDto filter)
    {
        var farms = await _farmRepository.GetFarmsByUserIdAsync(userId);

        var query = farms.AsQueryable();

        if (!string.IsNullOrEmpty(filter.Name))
            query = query.Where(f => f.Name.ToLower().Contains(filter.Name.ToLower()));

        if (filter.CreatedAfter.HasValue)
            query = query.Where(f => f.CreatedAt >= filter.CreatedAfter.Value);

        if (filter.CreatedBefore.HasValue)
            query = query.Where(f => f.CreatedAt <= filter.CreatedBefore.Value);

        var totalCount = query.Count();

        var items = query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(f => new FarmResponseDto
            {
                Id = f.Id,
                Name = f.Name,
                AnimalCount = f.Animals.Count(a => a.IsAlive),
                CreatedAt = f.CreatedAt
            }).ToList();

        return new PaginatedResponseDto<FarmResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<FarmResponseDto> GetFarmByIdAsync(int userId, int farmId)
    {
        var farm = await _farmRepository.GetFarmWithAnimalsAsync(farmId);
        if (farm == null || farm.UserId != userId)
            throw new Exception("Çiftlik bulunamadı.");

        return new FarmResponseDto
        {
            Id = farm.Id,
            Name = farm.Name,
            AnimalCount = farm.Animals.Count(a => a.IsAlive),
            CreatedAt = farm.CreatedAt
        };
    }

    public async Task<FarmResponseDto> UpdateFarmAsync(int userId, int farmId, FarmDto request)
    {
        var farm = await _farmRepository.GetByIdAsync(farmId);
        if (farm == null || farm.UserId != userId)
            throw new Exception("Çiftlik bulunamadı.");

        farm.Name = request.Name;
        _farmRepository.Update(farm);
        await _farmRepository.SaveAsync();

        return new FarmResponseDto
        {
            Id = farm.Id,
            Name = farm.Name,
            CreatedAt = farm.CreatedAt
        };
    }

    public async Task DeleteFarmAsync(int userId, int farmId)
    {
        var farm = await _farmRepository.GetByIdAsync(farmId);
        if (farm == null || farm.UserId != userId)
            throw new Exception("Çiftlik bulunamadı.");

        _farmRepository.Delete(farm);
        await _farmRepository.SaveAsync();
    }
}