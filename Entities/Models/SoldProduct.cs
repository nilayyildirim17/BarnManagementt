namespace Entities.Models;

public class SoldProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public DateTime ProducedAt { get; set; }
    public DateTime SoldAt { get; set; } = DateTime.UtcNow;
    public int AnimalId { get; set; }
}