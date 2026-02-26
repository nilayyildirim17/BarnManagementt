using Data.Context;
using Data.Repositories.Interfaces;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Concrete;

public class FarmRepository : GenericRepository<Farm>, IFarmRepository
{
    public FarmRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Farm?> GetByUserIdAsync(int userId) =>
        await _context.Farms
            .FirstOrDefaultAsync(f => f.UserId == userId);

    public async Task<Farm?> GetFarmWithAnimalsAsync(int farmId) =>
        await _context.Farms
            .Include(f => f.Animals)
            .FirstOrDefaultAsync(f => f.Id == farmId);

    public async Task<List<Farm>> GetFarmsByUserIdAsync(int userId) =>
        await _context.Farms
            .Include(f => f.Animals)
            .Where(f => f.UserId == userId)
            .ToListAsync();
}