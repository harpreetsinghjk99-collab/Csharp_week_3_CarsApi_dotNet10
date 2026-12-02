using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarsApi.Data;
using CarsApi.Models;

namespace CarsApi.Controllers;

[ApiController]
[Route("api/cars-dto")]
public class CarsDTOController : ControllerBase
{
    private readonly CarsDbContext _context;

    public CarsDTOController(CarsDbContext context)
    {
        _context = context;
    }

    // Mapping helper: Converts internal Car entity to public CarItemDto
    private static CarItemDto CarToDto(Car car) => new()
    {
        Id = car.Id,
        Make = car.Make,
        Model = car.Model,
        Year = car.Year,
        Price = car.Price,
        FuelType = car.FuelType,
        RegistrationNumber = car.RegistrationNumber
    };

    // GET: api/cars-dto
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarItemDto>>> GetCars()
    {
        var cars = await _context.Cars
            .Select(c => CarToDto(c))
            .ToListAsync();

        return Ok(cars);
    }

    // GET: api/cars-dto/1
    [HttpGet("{id}")]
    public async Task<ActionResult<CarItemDto>> GetCar(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null)
        {
            return NotFound();
        }

        return Ok(CarToDto(car));
    }

    // POST: api/cars-dto
    [HttpPost]
    public async Task<ActionResult<CarItemDto>> PostCar(CarItemDto carDto)
    {
        var car = new Car
        {
            Make = carDto.Make,
            Model = carDto.Model,
            Year = carDto.Year,
            Price = carDto.Price,
            FuelType = carDto.FuelType,
            RegistrationNumber = carDto.RegistrationNumber,
            // InternalCostPrice is controlled strictly by server logic, never the client
            InternalCostPrice = carDto.Price * 0.80m
        };

        _context.Cars.Add(car);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCar), new { id = car.Id }, CarToDto(car));
    }

    // PUT: api/cars-dto/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCar(int id, CarItemDto carDto)
    {
        if (id != carDto.Id)
        {
            return BadRequest();
        }

        var car = await _context.Cars.FindAsync(id);
        if (car == null)
        {
            return NotFound();
        }

        // Map only public DTO fields; InternalCostPrice remains protected
        car.Make = carDto.Make;
        car.Model = carDto.Model;
        car.Year = carDto.Year;
        car.Price = carDto.Price;
        car.FuelType = carDto.FuelType;
        car.RegistrationNumber = carDto.RegistrationNumber;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/cars-dto/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCar(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null)
        {
            return NotFound();
        }

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
