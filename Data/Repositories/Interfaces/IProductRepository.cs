using Entities.Models;

namespace Data.Repositories.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<List<Product>> GetProductsByAnimalIdAsync(int animalId);
    Task<List<Product>> GetUnsoldProductsAsync();
    Task ResetSequenceAsync();
    Task<Product?> GetProductByAnimalIdAsync(int animalId);
}