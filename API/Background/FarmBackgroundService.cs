using Data.Context;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Background;

public class FarmBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<FarmBackgroundService> _logger;

    public FarmBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<FarmBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Background Service başladı.");

        while (!stoppingToken.IsCancellationRequested)
        {
            await ProcessAnimalsAsync();
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task ProcessAnimalsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var now = DateTime.UtcNow;
        var animals = await context.Animals
            .Where(a => a.IsAlive)
            .ToListAsync();

        foreach (var animal in animals)
        {
            var deathTime = animal.CreatedAt.AddMinutes(animal.LifetimeInMinutes);
            if (now >= deathTime)
            {
                context.Animals.Remove(animal);
                _logger.LogInformation("Hayvan öldü ve silindi: {AnimalId} - {AnimalName}",
                    animal.Id, animal.Name);
                continue;
            }

            var nextProductionTime = animal.LastProductionTime
                .AddMinutes(animal.ProductionIntervalInMinutes);

            if (now >= nextProductionTime)
            {
                var product = new Product
                {
                    Name = $"{animal.Type} Ürünü",
                    SalePrice = animal.Price * 0.1m,
                    AnimalId = animal.Id
                };

                await context.Products.AddAsync(product);
                animal.LastProductionTime = now;

                _logger.LogInformation("Ürün üretildi: {AnimalId} - {AnimalName}",
                    animal.Id, animal.Name);
            }
        }

        await context.SaveChangesAsync();
    }
}