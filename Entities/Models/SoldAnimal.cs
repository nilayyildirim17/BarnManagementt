namespace Entities.Models;

public class SoldAnimal
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal SoldPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime SoldAt { get; set; } = DateTime.UtcNow;
    public int FarmId { get; set; }
}