
using Entities.Models;

namespace Data.Repositories.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<List<Product>> GetProductsByAnimalIdAsync(int animalId);
    Task<List<Product>> GetUnsoldProductsAsync();
}