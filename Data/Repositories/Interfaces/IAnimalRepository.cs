using Entities.Models;

namespace Data.Repositories.Interfaces;

public interface IAnimalRepository : IGenericRepository<Animal>
{
    Task<List<Animal>> GetAnimalsByFarmIdAsync(int farmId);
    Task<List<Animal>> GetAllAnimalsByFarmIdAsync(int farmId);
    Task<List<Animal>> GetAliveAnimalsAsync();
    Task ResetSequenceAsync();
}