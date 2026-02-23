using System.Security.Claims;
using Business.Services.Interfaces;
using Entities.DTOs.Farm;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FarmController : ControllerBase
{
    private readonly IFarmService _farmService;
    private readonly ILogger<FarmController> _logger;

    public FarmController(IFarmService farmService, ILogger<FarmController> logger)
    {
        _farmService = farmService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateFarm([FromBody] CreateFarmDto request)
    {
        try
        {
            var userId = GetUserId();
            var result = await _farmService.CreateFarmAsync(userId, request);
            _logger.LogInformation("Çiftlik oluşturuldu: {UserId}", userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Çiftlik oluşturma hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetMyFarm()
    {
        try
        {
            var userId = GetUserId();
            var result = await _farmService.GetFarmByUserIdAsync(userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Çiftlik getirme hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    public async Task<IActionResult> UpdateFarm([FromBody] CreateFarmDto request)
    {
        try
        {
            var userId = GetUserId();
            var result = await _farmService.UpdateFarmAsync(userId, request);
            _logger.LogInformation("Çiftlik güncellendi: {UserId}", userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Çiftlik güncelleme hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
}