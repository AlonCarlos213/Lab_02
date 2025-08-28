using Lab2_Carlos_Mamani.Models;
using Lab2_Carlos_Mamani.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Lab2_Carlos_Mamani.Controllers;

[ApiController]
[Route("CAMC/[controller]")] // e.g. CAMC/Cars
public class CarsController : ControllerBase
{
    // demo in-memory list
    private static readonly List<Car> _cars =
    [
        new Car { Id = 1, Plate = "ABC-123", TransitSite = "Arequipa", Color = "Red",   OwnerType = "Person",  OwnerId = 1 },
        new Car { Id = 2, Plate = "XYZ-999", TransitSite = "Lima",     Color = "Black", OwnerType = "Company", OwnerId = 1 }
    ];
    private static int _nextId = 3;

    // GET CAMC/Cars
    [HttpGet]
    public ActionResult<IEnumerable<Car>> GetAll() => Ok(_cars);

    // GET CAMC/Cars/{id}
    [HttpGet("{id:int}")]
    public ActionResult<Car> GetById(int id)
        => _cars.FirstOrDefault(c => c.Id == id) is { } car ? Ok(car) : NotFound();

    // POST CAMC/Cars
    [HttpPost]
    public ActionResult<Car> Create([FromBody] CreateCarDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");

        var car = new Car
        {
            Id = _nextId++,
            Plate       = dto.Plate,
            TransitSite = dto.TransitSite,
            Color       = dto.Color,
            OwnerType   = dto.OwnerType,
            OwnerId     = dto.OwnerId
        };

        _cars.Add(car);
        return CreatedAtAction(nameof(GetById), new { id = car.Id }, car);
    }

    // PUT CAMC/Cars/{id} (full replacement)
    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] UpdateCarDto dto)
    {
        var index = _cars.FindIndex(c => c.Id == id);
        if (index < 0) return NotFound();

        _cars[index] = new Car
        {
            Id          = id,
            Plate       = dto.Plate,
            TransitSite = dto.TransitSite,
            Color       = dto.Color,
            OwnerType   = dto.OwnerType,
            OwnerId     = dto.OwnerId
        };

        return NoContent();
    }

    // PATCH CAMC/Cars/{id}/transit-site (partial update)
    [HttpPatch("{id:int}/transit-site")]
    public IActionResult PatchTransitSite(int id, [FromBody] string newTransitSite)
    {
        var car = _cars.FirstOrDefault(c => c.Id == id);
        if (car is null) return NotFound();
        if (string.IsNullOrWhiteSpace(newTransitSite)) return BadRequest("Invalid transit site.");

        car.TransitSite = newTransitSite.Trim();
        return Ok(car);
    }

    // DELETE CAMC/Cars/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var car = _cars.FirstOrDefault(c => c.Id == id);
        if (car is null) return NotFound();

        _cars.Remove(car);
        return NoContent();
    }
}
