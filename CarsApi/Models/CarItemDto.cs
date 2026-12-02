using System.ComponentModel.DataAnnotations;
using CarsApi.Data;

namespace CarsApi.Models;

public class CarItemDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Car make is required.")]
    [StringLength(50, ErrorMessage = "Make cannot exceed 50 characters.")]
    public string Make { get; set; } = string.Empty;

    [Required(ErrorMessage = "Car model is required.")]
    [StringLength(50, ErrorMessage = "Model cannot exceed 50 characters.")]
    public string Model { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "Year must be between 1900 and 2100.")]
    public int Year { get; set; }

    [Range(0, 1000000, ErrorMessage = "Price must be between 0 and 1,000,000.")]
    public decimal Price { get; set; }

    public Fuel FuelType { get; set; }

    [Required(ErrorMessage = "Registration number is required.")]
    [RegularExpression(@"^[A-Z]{2}[0-9]{2}\s?[A-Z]{3}$", ErrorMessage = "Must be a valid UK registration format (e.g., AB22 XYZ).")]
    public string RegistrationNumber { get; set; } = string.Empty;
}
