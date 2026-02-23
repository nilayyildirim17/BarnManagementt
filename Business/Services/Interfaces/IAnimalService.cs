using Entities.DTOs.Animal;

namespace Business.Services.Interfaces;

public interface IAnimalService
{
    Task<AnimalResponseDto> BuyAnimalAsync(int userId, BuyAnimalDto request);
    Task<AnimalResponseDto> SellAnimalAsync(int userId, int animalId);
    Task<List<AnimalResponseDto>> GetAnimalsByUserAsync(int userId);
}