namespace Entities.DTOs.Product;

public class ProductResponseDto
{
    public int AnimalId { get; set; }
    public string AnimalName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public int Quantity { get; set; }
}