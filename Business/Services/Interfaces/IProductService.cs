using Entities.DTOs.Common;
using Entities.DTOs.Product;

namespace Business.Services.Interfaces;

public interface IProductService
{
    Task<ProductResponseDto> SellProductAsync(int userId, ProductDto request);
    Task<PaginatedResponseDto<ProductResponseDto>> GetProductsByUserAsync(int userId, ProductFilterDto filter);
}