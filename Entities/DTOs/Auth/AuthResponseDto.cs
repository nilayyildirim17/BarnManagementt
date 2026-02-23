namespace BarnManagement.Entities.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}