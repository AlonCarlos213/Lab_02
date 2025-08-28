using Lab2_Carlos_Mamani.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab2_Carlos_Mamani.Controllers;

[ApiController]
[Route("CAMC/[controller]")] // e.g. CAMC/Companies
public class CompaniesController : ControllerBase
{
    // In-memory store (demo only)
    private static readonly List<Company> _companies =
    [
        new Company { Id = 1, CompanyName = "Tecsup SAC", TaxId = "20454545454", Email = "contact@tecsup.pe" }
    ];
    private static int _nextId = 2;

    // GET CAMC/Companies
    [HttpGet]
    public ActionResult<IEnumerable<Company>> GetAll() => Ok(_companies);

    // GET CAMC/Companies/{id}
    [HttpGet("{id:int}")]
    public ActionResult<Company> GetById(int id)
        => _companies.FirstOrDefault(c => c.Id == id) is { } c ? Ok(c) : NotFound();

    // DTO for create/update
    public record CompanyCreateDto(string CompanyName, string TaxId, string Email);

    // POST CAMC/Companies
    [HttpPost]
    public ActionResult<Company> Create([FromBody] CompanyCreateDto dto)
    {
        if (dto is null) return BadRequest("Body is required.");

        var company = new Company
        {
            Id = _nextId++,
            CompanyName = dto.CompanyName,
            TaxId = dto.TaxId,
            Email = dto.Email
        };

        _companies.Add(company);
        return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
    }

    // PUT CAMC/Companies/{id} (full replacement)
    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] CompanyCreateDto dto)
    {
        var index = _companies.FindIndex(c => c.Id == id);
        if (index < 0) return NotFound();

        _companies[index] = new Company
        {
            Id = id,
            CompanyName = dto.CompanyName,
            TaxId = dto.TaxId,
            Email = dto.Email
        };

        return NoContent();
    }

    // PATCH CAMC/Companies/{id}/email (partial update)
    [HttpPatch("{id:int}/email")]
    public IActionResult PatchEmail(int id, [FromBody] string email)
    {
        var company = _companies.FirstOrDefault(c => c.Id == id);
        if (company is null) return NotFound();

        if (string.IsNullOrWhiteSpace(email)) return BadRequest("Email is required.");
        company.Email = email.Trim();

        return Ok(company);
    }

    // DELETE CAMC/Companies/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var company = _companies.FirstOrDefault(c => c.Id == id);
        if (company is null) return NotFound();

        _companies.Remove(company);
        return NoContent();
    }
}
