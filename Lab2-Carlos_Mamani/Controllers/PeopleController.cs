using Lab2_Carlos_Mamani.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab2_Carlos_Mamani.Controllers;

[ApiController]
[Route("CAMC/[controller]")] // e.g. CAMC/People
public class PeopleController : ControllerBase
{
    // In-memory store (demo only)
    private static readonly List<Person> _people =
    [
        new Person { Id = 1, Name = "Carlos", NationalId = "12345678", Email = "carlos@mail.com" }
    ];
    private static int _nextId = 2;

    // GET CAMC/People
    [HttpGet]
    public ActionResult<IEnumerable<Person>> GetAll() => Ok(_people);

    // GET CAMC/People/{id}
    [HttpGet("{id:int}")]
    public ActionResult<Person> GetById(int id)
        => _people.FirstOrDefault(p => p.Id == id) is { } person ? Ok(person) : NotFound();

    // DTO for create/update
    public record PersonCreateDto(string Name, string NationalId, string Email);

    // POST CAMC/People
    [HttpPost]
    public ActionResult<Person> Create([FromBody] PersonCreateDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");

        var person = new Person
        {
            Id = _nextId++,
            Name = dto.Name,
            NationalId = dto.NationalId,
            Email = dto.Email
        };

        _people.Add(person);
        return CreatedAtAction(nameof(GetById), new { id = person.Id }, person);
    }

    // PUT CAMC/People/{id} (full replacement)
    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] PersonCreateDto dto)
    {
        var index = _people.FindIndex(p => p.Id == id);
        if (index < 0) return NotFound();

        _people[index] = new Person
        {
            Id = id,
            Name = dto.Name,
            NationalId = dto.NationalId,
            Email = dto.Email
        };

        return NoContent();
    }

    // PATCH CAMC/People/{id}/email (partial update)
    [HttpPatch("{id:int}/email")]
    public IActionResult PatchEmail(int id, [FromBody] string email)
    {
        var person = _people.FirstOrDefault(p => p.Id == id);
        if (person is null) return NotFound();

        if (string.IsNullOrWhiteSpace(email)) return BadRequest("Email is required.");
        person.Email = email.Trim();

        return Ok(person);
    }

    // DELETE CAMC/People/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var person = _people.FirstOrDefault(p => p.Id == id);
        if (person is null) return NotFound();

        _people.Remove(person);
        return NoContent();
    }
}
