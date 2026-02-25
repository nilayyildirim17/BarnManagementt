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
            .Where(a => a.FarmId == farmId && a.IsAlive)
            .ToListAsync();

    public async Task<List<Animal>> GetAllAnimalsByFarmIdAsync(int farmId) =>
        await _context.Animals
            .Where(a => a.FarmId == farmId)
            .ToListAsync();

    public async Task<List<Animal>> GetAliveAnimalsAsync() =>
        await _context.Animals
            .Where(a => a.IsAlive)
            .ToListAsync();
    public async Task ResetSequenceAsync()
    {
        await _context.Database.ExecuteSqlRawAsync(@"
        SELECT setval(
            pg_get_serial_sequence('""Animals""', 'Id'),
            COALESCE((SELECT MAX(""Id"") FROM ""Animals""), 0) + 1,
            false)");
    }
}