using Microsoft.EntityFrameworkCore;

namespace CarsApi.Data;

public class CarsDbContext : DbContext
{
    public CarsDbContext(DbContextOptions<CarsDbContext> options) : base(options)
    {
    }

    public DbSet<Car> Cars => Set<Car>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Car>().HasData(
            new Car { Id = 1, Make = "Toyota", Model = "Corolla", Year = 2022, Price = 21500m, FuelType = Fuel.Hybrid, RegistrationNumber = "AB22 XYZ", InternalCostPrice = 17500m },
            new Car { Id = 2, Make = "Ford", Model = "Focus", Year = 2020, Price = 15400m, FuelType = Fuel.Petrol, RegistrationNumber = "CD20 MNO", InternalCostPrice = 12000m },
            new Car { Id = 3, Make = "Tesla", Model = "Model 3", Year = 2023, Price = 38990m, FuelType = Fuel.Electric, RegistrationNumber = "EF23 PQR", InternalCostPrice = 31000m },
            new Car { Id = 4, Make = "Volkswagen", Model = "Golf", Year = 2021, Price = 18200m, FuelType = Fuel.Diesel, RegistrationNumber = "GH21 STU", InternalCostPrice = 14200m }
        );
    }
}
