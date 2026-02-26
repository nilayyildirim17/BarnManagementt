using System.Security.Claims;
using Business.Services.Interfaces;
using Entities.DTOs.Animal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnimalController : ControllerBase
{
    private readonly IAnimalService _animalService;
    private readonly ILogger<AnimalController> _logger;

    public AnimalController(IAnimalService animalService, ILogger<AnimalController> logger)
    {
        _animalService = animalService;
        _logger = logger;
    }

    [HttpPost("buy")]
    public async Task<IActionResult> BuyAnimal([FromBody] AnimalDto request)
    {
        var userId = GetUserId();
        var result = await _animalService.BuyAnimalAsync(userId, request);
        _logger.LogInformation("Hayvan satın alındı: {UserId}", userId);
        return Ok(result);
    }

    [HttpPost("sell/{animalId}")]
    public async Task<IActionResult> SellAnimal(int animalId)
    {
        var userId = GetUserId();
        var result = await _animalService.SellAnimalAsync(userId, animalId);
        _logger.LogInformation("Hayvan satıldı: {UserId} - {AnimalId}", userId, animalId);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMyAnimals([FromQuery] AnimalFilterDto filter)
    {
        var userId = GetUserId();
        var result = await _animalService.GetAnimalsByUserAsync(userId, filter);
        return Ok(result);
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
}