using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarsApi.Data;

namespace CarsApi.Controllers;

[ApiController]
[Route("api/cars-async")]
public class CarsAsyncController : ControllerBase
{
    private readonly CarsDbContext _context;

    public CarsAsyncController(CarsDbContext context)
    {
        _context = context;
    }

    // GET: api/cars-async
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Car>>> GetCars()
    {
        return Ok(await _context.Cars.ToListAsync());
    }

    // GET: api/cars-async/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Car>> GetCar(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null)
        {
            return NotFound();
        }

        return Ok(car);
    }

    // POST: api/cars-async
    [HttpPost]
    public async Task<ActionResult<Car>> PostCar(Car car)
    {
        _context.Cars.Add(car);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCar), new { id = car.Id }, car);
    }

    // PUT: api/cars-async/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCar(int id, Car updatedCar)
    {
        if (id != updatedCar.Id)
        {
            return BadRequest();
        }

        var existingCar = await _context.Cars.FindAsync(id);
        if (existingCar == null)
        {
            return NotFound();
        }

        existingCar.Make = updatedCar.Make;
        existingCar.Model = updatedCar.Model;
        existingCar.Year = updatedCar.Year;
        existingCar.Price = updatedCar.Price;
        existingCar.FuelType = updatedCar.FuelType;
        existingCar.RegistrationNumber = updatedCar.RegistrationNumber;
        existingCar.InternalCostPrice = updatedCar.InternalCostPrice;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/cars-async/5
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
