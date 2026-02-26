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
    public async Task<IActionResult> CreateFarm([FromBody] FarmDto request)
    {
        var userId = GetUserId();
        var result = await _farmService.CreateFarmAsync(userId, request);
        _logger.LogInformation("Çiftlik oluşturuldu: {UserId}", userId);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMyFarms([FromQuery] FarmFilterDto filter)
    {
        var userId = GetUserId();
        var result = await _farmService.GetFarmsByUserAsync(userId, filter);
        return Ok(result);
    }

    [HttpGet("{farmId}")]
    public async Task<IActionResult> GetFarmById(int farmId)
    {
        var userId = GetUserId();
        var result = await _farmService.GetFarmByIdAsync(userId, farmId);
        return Ok(result);
    }

    [HttpPut("{farmId}")]
    public async Task<IActionResult> UpdateFarm(int farmId, [FromBody] FarmDto request)
    {
        var userId = GetUserId();
        var result = await _farmService.UpdateFarmAsync(userId, farmId, request);
        _logger.LogInformation("Çiftlik güncellendi: {UserId} - {FarmId}", userId, farmId);
        return Ok(result);
    }

    [HttpDelete("{farmId}")]
    public async Task<IActionResult> DeleteFarm(int farmId)
    {
        var userId = GetUserId();
        await _farmService.DeleteFarmAsync(userId, farmId);
        _logger.LogInformation("Çiftlik silindi: {UserId} - {FarmId}", userId, farmId);
        return Ok("Çiftlik silindi.");
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
}