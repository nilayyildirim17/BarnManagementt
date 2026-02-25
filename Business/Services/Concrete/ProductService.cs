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

    public ProductService(
        IProductRepository productRepository,
        IAnimalRepository animalRepository,
        IFarmRepository farmRepository,
        IUserRepository userRepository)
    {
        _productRepository = productRepository;
        _animalRepository = animalRepository;
        _farmRepository = farmRepository;
        _userRepository = userRepository;
    }

    public async Task<ProductResponseDto> SellProductAsync(int userId, SellProductDto request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("Kullanıcı bulunamadı.");

        var products = await _productRepository.GetProductsByAnimalIdAsync(request.AnimalId);
        if (products == null || !products.Any())
            throw new Exception("Bu hayvana ait ürün bulunamadı.");

        var totalQuantity = products.Sum(p => p.Quantity);
        if (request.Quantity > totalQuantity)
            throw new Exception($"Yeterli ürün yok. Mevcut: {totalQuantity}");

        var farm = await _farmRepository.GetByUserIdAsync(userId);
        var firstProduct = products.First();

        if (firstProduct.AnimalId != null)
        {
            var animal = await _animalRepository.GetByIdAsync(firstProduct.AnimalId.Value);
            if (animal != null && animal.FarmId != farm!.Id)
                throw new Exception("Bu ürün size ait değil.");
        }

        user.Balance += firstProduct.SalePrice * request.Quantity;
        _userRepository.Update(user);

        var remaining = request.Quantity;
        foreach (var product in products)
        {
            if (remaining <= 0) break;

            if (product.Quantity <= remaining)
            {
                remaining -= product.Quantity;
                _productRepository.Delete(product);
            }
            else
            {
                product.Quantity -= remaining;
                remaining = 0;
                _productRepository.Update(product);
            }
        }

        await _productRepository.SaveAsync();
        await _productRepository.ResetSequenceAsync();

        var remainingProducts = await _productRepository.GetProductsByAnimalIdAsync(request.AnimalId);
        if (!remainingProducts.Any())
        {
            var deadAnimal = await _animalRepository.GetByIdAsync(request.AnimalId);
            if (deadAnimal != null && !deadAnimal.IsAlive)
            {
                _animalRepository.Delete(deadAnimal);
                await _animalRepository.SaveAsync();
                await _animalRepository.ResetSequenceAsync();
            }
        }

        var animalInfo = await _animalRepository.GetByIdAsync(request.AnimalId);

        return new ProductResponseDto
        {
            AnimalId = request.AnimalId,
            AnimalName = animalInfo?.Name ?? "Bilinmiyor",
            ProductName = firstProduct.Name,
            SalePrice = firstProduct.SalePrice,
            Quantity = totalQuantity - request.Quantity
        };
    }
    public async Task<List<ProductResponseDto>> GetProductsByUserAsync(int userId)
    {
        var farm = await _farmRepository.GetByUserIdAsync(userId);
        if (farm == null)
            throw new Exception("Çiftlik bulunamadı.");

        var allAnimals = await _animalRepository.GetAllAnimalsByFarmIdAsync(farm.Id);
        var products = new List<ProductResponseDto>();

        foreach (var animal in allAnimals)
        {
            var animalProducts = await _productRepository.GetProductsByAnimalIdAsync(animal.Id);
            var totalQuantity = animalProducts.Sum(p => p.Quantity);

            if (totalQuantity > 0)
            {
                var firstProduct = animalProducts.First();
                products.Add(new ProductResponseDto
                {
                    AnimalId = animal.Id,
                    AnimalName = animal.Name,
                    ProductName = firstProduct.Name,
                    SalePrice = firstProduct.SalePrice,
                    Quantity = totalQuantity
                });
            }
        }

        return products;
    }
}