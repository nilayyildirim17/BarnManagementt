namespace Entities.Models;

public class AnimalType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;       
    public string ProductName { get; set; } = string.Empty; 
    public decimal Price { get; set; }                      
    public decimal ProductSalePrice { get; set; }           
    public int LifetimeInYears { get; set; }               
    public int ProductionIntervalInMinutes { get; set; }    
}