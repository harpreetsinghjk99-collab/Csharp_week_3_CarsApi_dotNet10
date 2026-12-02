using Microsoft.AspNetCore.Mvc;
using CarsApi.Data;

namespace CarsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly CarsDbContext _context;

    public CarsController(CarsDbContext context)
    {
        _context = context;
    }

    // GET: api/cars
    [HttpGet]
    public ActionResult<IEnumerable<Car>> GetCars()
    {
        return Ok(_context.Cars.ToList());
    }

    // GET: api/cars/1
    [HttpGet("{id}")]
    public ActionResult<Car> GetCar(int id)
    {
        var car = _context.Cars.Find(id);
        if (car == null)
        {
            return NotFound();
        }

        return Ok(car);
    }

    // POST: api/cars
    [HttpPost]
    public ActionResult<Car> PostCar(Car car)
    {
        _context.Cars.Add(car);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetCar), new { id = car.Id }, car);
    }

    // PUT: api/cars/1
    [HttpPut("{id}")]
    public IActionResult PutCar(int id, Car updatedCar)
    {
        if (id != updatedCar.Id)
        {
            return BadRequest();
        }

        var existingCar = _context.Cars.Find(id);
        if (existingCar == null)
        {
            return NotFound();
        }

        existingCar.Make = updatedCar.Make;
        existingCar.Model = updatedCar.Model;
        existingCar.Year = updatedCar.Year;
        existingCar.Price = updatedCar.Price;
        existingCar.FuelType = updatedCar.FuelType;
        // the evloved fields that were added to the Car model
        existingCar.RegistrationNumber = updatedCar.RegistrationNumber;
        existingCar.InternalCostPrice = updatedCar.InternalCostPrice;


        _context.SaveChanges();

        return NoContent();
    }

    // DELETE: api/cars/1
    [HttpDelete("{id}")]
    public IActionResult DeleteCar(int id)
    {
        var car = _context.Cars.Find(id);
        if (car == null)
        {
            return NotFound();
        }

        _context.Cars.Remove(car);
        _context.SaveChanges();

        return NoContent();
    }
}
