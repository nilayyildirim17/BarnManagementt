using Business.Services.Interfaces;
using Data.Repositories.Interfaces;
using Entities.DTOs.Animal;
using Entities.Models;

namespace Business.Services.Concrete;

public class AnimalService : IAnimalService
{
    private readonly IAnimalRepository _animalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAnimalTypeRepository _animalTypeRepository;
    private readonly ISoldAnimalRepository _soldAnimalRepository;

    public AnimalService(
        IAnimalRepository animalRepository,
        IFarmRepository farmRepository,
        IUserRepository userRepository,
        IAnimalTypeRepository animalTypeRepository,
        ISoldAnimalRepository soldAnimalRepository)
    {
        _animalRepository = animalRepository;
        _farmRepository = farmRepository;
        _userRepository = userRepository;
        _animalTypeRepository = animalTypeRepository;
        _soldAnimalRepository = soldAnimalRepository;
    }

    public async Task<AnimalResponseDto> BuyAnimalAsync(int userId, BuyAnimalDto request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("Kullanıcı bulunamadı.");

        var animalType = await _animalTypeRepository.GetByIdAsync(request.AnimalTypeId);
        if (animalType == null)
            throw new Exception("Hayvan türü bulunamadı.");

        if (user.Balance < animalType.Price)
            throw new Exception("Yetersiz bakiye.");

        var farm = await _farmRepository.GetByUserIdAsync(userId);
        if (farm == null)
            throw new Exception("Önce bir çiftlik oluşturun.");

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
        var farm = await _farmRepository.GetByUserIdAsync(userId);
        if (farm == null)
            throw new Exception("Çiftlik bulunamadı.");

        var animal = await _animalRepository.GetByIdAsync(animalId);
        if (animal == null || animal.FarmId != farm.Id)
            throw new Exception("Hayvan bulunamadı.");

        var user = await _userRepository.GetByIdAsync(userId);
        var soldPrice = animal.Price / 2;
        user!.Balance += soldPrice;
        _userRepository.Update(user);

        // SoldAnimal tablosuna taşı
        var soldAnimal = new SoldAnimal
        {
            Name = animal.Name,
            Type = animal.Type,
            Price = animal.Price,
            SoldPrice = soldPrice,
            CreatedAt = animal.CreatedAt,
            SoldAt = DateTime.UtcNow,
            FarmId = animal.FarmId
        };

        await _soldAnimalRepository.AddAsync(soldAnimal);
        await _soldAnimalRepository.SaveAsync();

        // Animals tablosundan sil
        _animalRepository.Delete(animal);
        await _animalRepository.SaveAsync();

        return new AnimalResponseDto
        {
            Id = soldAnimal.Id,
            Name = soldAnimal.Name,
            Type = soldAnimal.Type,
            Price = soldAnimal.Price,
            IsAlive = false,
            RemainingBalance = user.Balance
        };
    }

    public async Task<List<AnimalResponseDto>> GetAnimalsByUserAsync(int userId)
    {
        var farm = await _farmRepository.GetByUserIdAsync(userId);
        if (farm == null)
            throw new Exception("Çiftlik bulunamadı.");

        var animals = await _animalRepository.GetAnimalsByFarmIdAsync(farm.Id);
        return animals.Select(a => new AnimalResponseDto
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
    }
}