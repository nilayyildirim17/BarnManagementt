using Business.Services.Interfaces;
using Data.Repositories.Interfaces;
using Entities.DTOs.Farm;
using Entities.Models;

namespace Business.Services.Concrete;

public class FarmService : IFarmService
{
    private readonly IFarmRepository _farmRepository;
    private readonly IUserRepository _userRepository;

    public FarmService(IFarmRepository farmRepository, IUserRepository userRepository)
    {
        _farmRepository = farmRepository;
        _userRepository = userRepository;
    }

    public async Task<FarmResponseDto> CreateFarmAsync(int userId, CreateFarmDto request)
    {
        var existingFarm = await _farmRepository.GetByUserIdAsync(userId);
        if (existingFarm != null)
            throw new Exception("Zaten bir çiftliğiniz var.");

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
            CreatedAt = farm.CreatedAt,
            AnimalCount = 0
        };
    }

    public async Task<FarmResponseDto> GetFarmByUserIdAsync(int userId)
    {
        var farm = await _farmRepository.GetByUserIdAsync(userId);
        if (farm == null)
            throw new Exception("Çiftlik bulunamadı.");

        var farmWithAnimals = await _farmRepository.GetFarmWithAnimalsAsync(farm.Id);

        return new FarmResponseDto
        {
            Id = farm.Id,
            Name = farm.Name,
            CreatedAt = farm.CreatedAt,
            AnimalCount = farmWithAnimals!.Animals.Count(a => a.IsAlive)
        };
    }

    public async Task<FarmResponseDto> UpdateFarmAsync(int userId, CreateFarmDto request)
    {
        var farm = await _farmRepository.GetByUserIdAsync(userId);
        if (farm == null)
            throw new Exception("Çiftlik bulunamadı.");

        farm.Name = request.Name;

        _farmRepository.Update(farm);
        await _farmRepository.SaveAsync();

        return new FarmResponseDto
        {
            Id = farm.Id,
            Name = farm.Name,
            CreatedAt = farm.CreatedAt,
            AnimalCount = 0
        };
    }
}