using Data.Context;
using Data.Repositories.Interfaces;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Concrete;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Product>> GetProductsByAnimalIdAsync(int animalId) =>
        await _context.Products
            .Where(p => p.AnimalId == animalId)
            .ToListAsync();

    public async Task<List<Product>> GetUnsoldProductsAsync() =>
        await _context.Products.ToListAsync();

    public async Task<Product?> GetProductByAnimalIdAsync(int animalId) =>
        await _context.Products
            .FirstOrDefaultAsync(p => p.AnimalId == animalId);

    public async Task ResetSequenceAsync()
    {
        await _context.Database.ExecuteSqlRawAsync(@"
        SELECT setval(
            pg_get_serial_sequence('""Products""', 'Id'),
            COALESCE((SELECT MAX(""Id"") FROM ""Products""), 0) + 1,
            false)");
    }
}