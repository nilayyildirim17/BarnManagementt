using System.Text.Json.Serialization;

namespace Entities.DTOs.Product;

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    [JsonIgnore]
    public bool IsSold { get; set; }
    public DateTime ProducedAt { get; set; }
    public int AnimalId { get; set; }
}