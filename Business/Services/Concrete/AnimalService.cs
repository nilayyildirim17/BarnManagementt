using Business.Services.Interfaces;
using Data.Repositories.Interfaces;
using Entities.DTOs.Animal;
using Entities.DTOs.Common;
using Entities.Models;

namespace Business.Services.Concrete;

public class AnimalService : IAnimalService
{
    private readonly IAnimalRepository _animalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAnimalTypeRepository _animalTypeRepository;

    public AnimalService(
        IAnimalRepository animalRepository,
        IFarmRepository farmRepository,
        IUserRepository userRepository,
        IAnimalTypeRepository animalTypeRepository)
    {
        _animalRepository = animalRepository;
        _farmRepository = farmRepository;
        _userRepository = userRepository;
        _animalTypeRepository = animalTypeRepository;
    }

    public async Task<AnimalResponseDto> BuyAnimalAsync(int userId, AnimalDto request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("Kullanıcı bulunamadı.");

        var animalType = await _animalTypeRepository.GetByIdAsync(request.AnimalTypeId);
        if (animalType == null)
            throw new Exception("Hayvan türü bulunamadı.");

        if (user.Balance < animalType.Price)
            throw new Exception("Yetersiz bakiye.");

        var farm = await _farmRepository.GetByIdAsync(request.FarmId);
        if (farm == null || farm.UserId != userId)
            throw new Exception("Çiftlik bulunamadı.");

        user.Balance -= animalType.Price;
        _userRepository.Update(user);

        var animal = new Animal
        {
            Name = string.IsNullOrEmpty(request.CustomName) ? animalType.Name : request.CustomName,
            Type = animalType.Name,
            Price = animalType.Price,
            LifetimeInMinutes = animalType.LifetimeInYears * 10,
            ProductionIntervalInMinutes = animalType.ProductionIntervalInMinutes,
            AnimalTypeId = animalType.Id,
            FarmId = farm.Id
        };

        await _animalRepository.AddAsync(animal);
        await _animalRepository.SaveAsync();

        return new AnimalResponseDto
        {
            Id = animal.Id,
            Name = animal.Name,
            Type = animal.Type,
            Price = animal.Price,
            IsAlive = animal.IsAlive,
            LifetimeInMinutes = animal.LifetimeInMinutes,
            ProductionIntervalInMinutes = animal.ProductionIntervalInMinutes,
            CreatedAt = animal.CreatedAt,
            LastProductionTime = animal.LastProductionTime,
            RemainingBalance = user.Balance
        };
    }

    public async Task<AnimalResponseDto> SellAnimalAsync(int userId, int animalId)
    {
        var animal = await _animalRepository.GetByIdAsync(animalId);
        if (animal == null)
            throw new Exception("Hayvan bulunamadı.");

        var farm = await _farmRepository.GetByIdAsync(animal.FarmId);
        if (farm == null || farm.UserId != userId)
            throw new Exception("Bu hayvan size ait değil.");

        var user = await _userRepository.GetByIdAsync(userId);
        var soldPrice = animal.Price / 2;
        user!.Balance += soldPrice;
        _userRepository.Update(user);

        animal.IsAlive = false;
        _animalRepository.Update(animal);
        await _animalRepository.SaveAsync();
        await _animalRepository.ResetSequenceAsync();

        return new AnimalResponseDto
        {
            Id = animal.Id,
            Name = animal.Name,
            Type = animal.Type,
            Price = animal.Price,
            IsAlive = false,
            RemainingBalance = user.Balance
        };
    }

    public async Task<PaginatedResponseDto<AnimalResponseDto>> GetAnimalsByUserAsync(int userId, AnimalFilterDto filter)
    {
        var farms = await _farmRepository.GetFarmsByUserIdAsync(userId);
        var allAnimals = new List<Animal>();

        foreach (var farm in farms)
        {
            // FarmId filtresi varsa sadece o çiftliği getir
            if (filter.FarmId.HasValue && farm.Id != filter.FarmId.Value)
                continue;

            var animals = await _animalRepository.GetAllAnimalsByFarmIdAsync(farm.Id);
            allAnimals.AddRange(animals);
        }

        var query = allAnimals.Where(a => a.IsAlive).AsQueryable();

        if (!string.IsNullOrEmpty(filter.Name))
            query = query.Where(a => a.Name.ToLower().Contains(filter.Name.ToLower()));

        if (!string.IsNullOrEmpty(filter.Type))
            query = query.Where(a => a.Type.ToLower().Contains(filter.Type.ToLower()));

        if (filter.MinPrice.HasValue)
            query = query.Where(a => a.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(a => a.Price <= filter.MaxPrice.Value);

        var totalCount = query.Count();

        var items = query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(a => new AnimalResponseDto
            {
                Id = a.Id,
                Name = a.Name,
                Type = a.Type,
                Price = a.Price,
                IsAlive = a.IsAlive,
                LifetimeInMinutes = a.LifetimeInMinutes,
                ProductionIntervalInMinutes = a.ProductionIntervalInMinutes,
                CreatedAt = a.CreatedAt,
                LastProductionTime = a.LastProductionTime,
                RemainingBalance = 0
            }).ToList();

        return new PaginatedResponseDto<AnimalResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }
}