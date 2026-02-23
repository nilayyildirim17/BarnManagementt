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
    public async Task<IActionResult> BuyAnimal([FromBody] BuyAnimalDto request)
    {
        try
        {
            var userId = GetUserId();
            var result = await _animalService.BuyAnimalAsync(userId, request);
            _logger.LogInformation(
                "Hayvan satın alındı: {UserId} - {AnimalTypeId}", userId, request.AnimalTypeId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Hayvan satın alma hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("sell/{animalId}")]
    public async Task<IActionResult> SellAnimal(int animalId)
    {
        try
        {
            var userId = GetUserId();
            var result = await _animalService.SellAnimalAsync(userId, animalId);
            _logger.LogInformation(
                "Hayvan satıldı: {UserId} - {AnimalId}", userId, animalId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Hayvan satma hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetMyAnimals()
    {
        try
        {
            var userId = GetUserId();
            var result = await _animalService.GetAnimalsByUserAsync(userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Hayvan listesi hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
}