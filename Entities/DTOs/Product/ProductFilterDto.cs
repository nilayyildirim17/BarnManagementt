namespace Entities.DTOs.Product;

public class ProductFilterDto
{
    public string? AnimalName { get; set; }
    public string? ProductName { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}