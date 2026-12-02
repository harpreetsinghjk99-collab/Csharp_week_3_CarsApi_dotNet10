namespace CarsApi.Data;

public class Car
{
    public int Id { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal Price { get; set; }
    public Fuel FuelType { get; set; }

    // Evolved schema fields
    public string RegistrationNumber { get; set; } = string.Empty;
    public decimal InternalCostPrice { get; set; }
}
