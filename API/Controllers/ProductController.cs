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
    public async Task<IActionResult> SellProduct([FromBody] ProductDto request)
    {
        var userId = GetUserId();
        var result = await _productService.SellProductAsync(userId, request);
        _logger.LogInformation("Ürün satıldı: {UserId} - {AnimalId}", userId, request.AnimalId);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMyProducts([FromQuery] ProductFilterDto filter)
    {
        var userId = GetUserId();
        var result = await _productService.GetProductsByUserAsync(userId, filter);
        return Ok(result);
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
}