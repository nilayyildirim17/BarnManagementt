using Data.Context;
using Data.Repositories.Interfaces;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Concrete;

public class AnimalRepository : GenericRepository<Animal>, IAnimalRepository
{
    public AnimalRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Animal>> GetAnimalsByFarmIdAsync(int farmId) =>
        await _context.Animals
            .Where(a => a.FarmId == farmId)
            .ToListAsync();

    public async Task<List<Animal>> GetAliveAnimalsAsync() =>
        await _context.Animals
            .Where(a => a.IsAlive)
            .ToListAsync();
}