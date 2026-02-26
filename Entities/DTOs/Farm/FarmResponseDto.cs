namespace Entities.DTOs.Farm;

public class FarmResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int AnimalCount { get; set; }
    public DateTime CreatedAt { get; set; }
}