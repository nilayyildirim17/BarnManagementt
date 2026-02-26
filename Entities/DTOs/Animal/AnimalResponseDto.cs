using System.Text.Json.Serialization;

namespace Entities.DTOs.Animal;

public class AnimalResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Price { get; set; }

    [JsonIgnore]
    public bool IsAlive { get; set; }

    [JsonIgnore]
    public int LifetimeInMinutes { get; set; }

    [JsonIgnore]
    public int ProductionIntervalInMinutes { get; set; }

    [JsonIgnore]
    public decimal RemainingBalance { get; set; }

    [JsonIgnore]
    public DateTime LastProductionTime { get; set; }

    public int LifetimeInYears => LifetimeInMinutes / 10;
    public string ProductionInterval => $"{ProductionIntervalInMinutes} dakikada bir";
    public DateTime CreatedAt { get; set; }
}