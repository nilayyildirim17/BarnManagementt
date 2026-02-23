using System.Security.Claims;
using Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductController> _logger;

    public ProductController(IProductService productService, ILogger<ProductController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [HttpPost("sell/{productId}")]
    public async Task<IActionResult> SellProduct(int productId)
    {
        try
        {
            var userId = GetUserId();
            var result = await _productService.SellProductAsync(userId, productId);
            _logger.LogInformation(
                "Ürün satıldı: {UserId} - {ProductId}", userId, productId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Ürün satma hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetMyProducts()
    {
        try
        {
            var userId = GetUserId();
            var result = await _productService.GetProductsByUserAsync(userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Ürün listesi hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
}