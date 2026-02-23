using Business.Services.Interfaces;
using Data.Repositories.Interfaces;
using Entities.DTOs.Product;
using Entities.Models;

namespace Business.Services.Concrete;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IAnimalRepository _animalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IUserRepository _userRepository;
    private readonly ISoldProductRepository _soldProductRepository;

    public ProductService(
        IProductRepository productRepository,
        IAnimalRepository animalRepository,
        IFarmRepository farmRepository,
        IUserRepository userRepository,
        ISoldProductRepository soldProductRepository)
    {
        _productRepository = productRepository;
        _animalRepository = animalRepository;
        _farmRepository = farmRepository;
        _userRepository = userRepository;
        _soldProductRepository = soldProductRepository;
    }

    public async Task<ProductResponseDto> SellProductAsync(int userId, int productId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("Kullanıcı bulunamadı.");

        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            throw new Exception("Ürün bulunamadı.");

        if (product.IsSold)
            throw new Exception("Bu ürün zaten satıldı.");

        var farm = await _farmRepository.GetByUserIdAsync(userId);
        var animal = await _animalRepository.GetByIdAsync(product.AnimalId);
        if (animal == null || animal.FarmId != farm!.Id)
            throw new Exception("Bu ürün size ait değil.");

        user.Balance += product.SalePrice;
        _userRepository.Update(user);

        var soldProduct = new SoldProduct
        {
            Name = product.Name,
            SalePrice = product.SalePrice,
            ProducedAt = product.ProducedAt,
            SoldAt = DateTime.UtcNow,
            AnimalId = product.AnimalId
        };

        await _soldProductRepository.AddAsync(soldProduct);
        await _soldProductRepository.SaveAsync();

        _productRepository.Delete(product);
        await _productRepository.SaveAsync();

        return new ProductResponseDto
        {
            Id = soldProduct.Id,
            Name = soldProduct.Name,
            SalePrice = soldProduct.SalePrice,
            IsSold = true,
            ProducedAt = soldProduct.ProducedAt,
            AnimalId = soldProduct.AnimalId
        };
    }

    public async Task<List<ProductResponseDto>> GetProductsByUserAsync(int userId)
    {
        var farm = await _farmRepository.GetByUserIdAsync(userId);
        if (farm == null)
            throw new Exception("Çiftlik bulunamadı.");

        var farmWithAnimals = await _farmRepository.GetFarmWithAnimalsAsync(farm.Id);
        var products = new List<ProductResponseDto>();

        foreach (var animal in farmWithAnimals!.Animals)
        {
            var animalProducts = await _productRepository.GetProductsByAnimalIdAsync(animal.Id);
            products.AddRange(animalProducts.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                SalePrice = p.SalePrice,
                IsSold = p.IsSold,
                ProducedAt = p.ProducedAt,
                AnimalId = p.AnimalId
            }));
        }

        return products;
    }
}