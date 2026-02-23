namespace Entities.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public bool IsSold { get; set; } = false;
    public DateTime ProducedAt { get; set; } = DateTime.UtcNow;
    
    public int AnimalId { get; set; }
    public Animal Animal { get; set; } = null!;
}