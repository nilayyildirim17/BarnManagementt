namespace Entities.Models;

public class Animal
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int LifetimeInMinutes { get; set; }
    public int ProductionIntervalInMinutes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastProductionTime { get; set; } = DateTime.UtcNow;
    public bool IsAlive { get; set; } = true;
    
    public int FarmId { get; set; }
    public Farm Farm { get; set; } = null!;
    public int AnimalTypeId { get; set; }
    public AnimalType AnimalType { get; set; } = null!;
    
    public ICollection<Product> Products { get; set; } = new List<Product>();
}