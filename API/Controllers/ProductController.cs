using System.Security.Claims;
using Business.Services.Interfaces;
using Entities.DTOs.Product;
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

    [HttpPost("sell")]
    public async Task<IActionResult> SellProduct([FromBody] SellProductDto request)
    {
        try
        {
            var userId = GetUserId();
            var result = await _productService.SellProductAsync(userId, request);
            _logger.LogInformation(
                "Ürün satıldı: {UserId} - {AnimalId}", userId, request.AnimalId);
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