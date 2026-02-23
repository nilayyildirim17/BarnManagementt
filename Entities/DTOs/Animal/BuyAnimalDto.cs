namespace Entities.DTOs.Animal;

public class BuyAnimalDto
{
    public int AnimalTypeId { get; set; }
    public string CustomName { get; set; } = string.Empty;
}