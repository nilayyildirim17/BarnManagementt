using Entities.Models;

namespace Data.Repositories.Interfaces;

public interface IFarmRepository : IGenericRepository<Farm>
{
    Task<Farm?> GetByUserIdAsync(int userId);
    Task<Farm?> GetFarmWithAnimalsAsync(int farmId);
}