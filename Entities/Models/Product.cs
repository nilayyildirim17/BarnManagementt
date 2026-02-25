namespace Entities.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public int Quantity { get; set; } = 1;
    public DateTime ProducedAt { get; set; } = DateTime.UtcNow;

    public int? AnimalId { get; set; }
    public Animal? Animal { get; set; }
}