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
        await _context.Products
            .Where(p => !p.IsSold)
            .ToListAsync();
}