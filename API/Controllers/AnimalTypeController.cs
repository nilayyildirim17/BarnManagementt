using Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnimalTypeController : ControllerBase
{
    private readonly IAnimalTypeRepository _animalTypeRepository;
    private readonly ILogger<AnimalTypeController> _logger;

    public AnimalTypeController(
        IAnimalTypeRepository animalTypeRepository,
        ILogger<AnimalTypeController> logger)
    {
        _animalTypeRepository = animalTypeRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAnimalTypes()
    {
        try
        {
            var animalTypes = await _animalTypeRepository.GetAllAsync();
            return Ok(animalTypes);
        }
        catch (Exception ex)
        {
            _logger.LogError("Hayvan türleri getirme hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }
}