using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Farm> Farms { get; set; }
    public DbSet<Animal> Animals { get; set; }
    public DbSet<SoldAnimal> SoldAnimals { get; set; }
    public DbSet<AnimalType> AnimalTypes { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<SoldProduct> SoldProducts { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Farm>()
            .HasOne(f => f.User)
            .WithOne(u => u.Farm)
            .HasForeignKey<Farm>(f => f.UserId);

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Farm)
            .WithMany(f => f.Animals)
            .HasForeignKey(a => a.FarmId);

        modelBuilder.Entity<Animal>()
            .Property(a => a.Price)
            .HasPrecision(18, 2);
        
        modelBuilder.Entity<Animal>()
            .HasOne(a => a.AnimalType)
            .WithMany()
            .HasForeignKey(a => a.AnimalTypeId);

        modelBuilder.Entity<AnimalType>().HasData(
            new AnimalType
            {
                Id = 1,
                Name = "İnek",
                ProductName = "Süt",
                Price = 200,
                ProductSalePrice = 50,
                LifetimeInYears = 10,
                ProductionIntervalInMinutes = 2
            },
            new AnimalType
            {
                Id = 2,
                Name = "Tavuk",
                ProductName = "Yumurta",
                Price = 50,
                ProductSalePrice = 10,
                LifetimeInYears = 3,
                ProductionIntervalInMinutes = 1
            },
            new AnimalType
            {
                Id = 3,
                Name = "Koyun",
                ProductName = "Yün",
                Price = 150,
                ProductSalePrice = 30,
                LifetimeInYears = 7,
                ProductionIntervalInMinutes = 3
            },
            new AnimalType
            {
                Id = 4,
                Name = "Arı",
                ProductName = "Bal",
                Price = 100,
                ProductSalePrice = 40,
                LifetimeInYears = 2,
                ProductionIntervalInMinutes = 4
            }
        );

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Animal)
            .WithMany(a => a.Products)
            .HasForeignKey(p => p.AnimalId);

        modelBuilder.Entity<Product>()
            .Property(p => p.SalePrice)
            .HasPrecision(18, 2);
    }
}