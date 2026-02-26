using Entities.DTOs.Animal;
using Entities.DTOs.Common;

namespace Business.Services.Interfaces;

public interface IAnimalService
{
    Task<AnimalResponseDto> BuyAnimalAsync(int userId, AnimalDto request);
    Task<AnimalResponseDto> SellAnimalAsync(int userId, int animalId);
    Task<PaginatedResponseDto<AnimalResponseDto>> GetAnimalsByUserAsync(int userId, AnimalFilterDto filter);
}