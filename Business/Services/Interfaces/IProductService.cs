using Entities.DTOs.Product;

namespace Business.Services.Interfaces;

public interface IProductService
{
    Task<ProductResponseDto> SellProductAsync(int userId, SellProductDto request);
    Task<List<ProductResponseDto>> GetProductsByUserAsync(int userId);
}