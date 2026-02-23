using System.Security.Claims;
using Business.Services.Interfaces;
using Entities.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UserController> _logger;

    public UserController(IUserService userService, ILogger<UserController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        try
        {
            var userId = GetUserId();
            var result = await _userService.GetUserByIdAsync(userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Kullanıcı getirme hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUserDto request)
    {
        try
        {
            var userId = GetUserId();
            var result = await _userService.UpdateUserAsync(userId, request);
            _logger.LogInformation("Kullanıcı güncellendi: {UserId}", userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Kullanıcı güncelleme hatası: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
    }

    // Token'dan UserId okuma - tüm controller'larda kullanacağız
    private int GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(claim!);
    }
}