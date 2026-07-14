using FormateurAI.Data;
using FormateurAI.DTOs;
using FormateurAI.Mapping;
using FormateurAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormateurAI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) => _db = db;

    /// <summary>List all categories with their formations.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategorieDto>>> GetAll()
    {
        var items = await _db.Categories
            .Include(c => c.Formations)
            .AsNoTracking()
            .ToListAsync();
        return Ok(items.Select(c => c.ToDto()));
    }

    /// <summary>Get one category by id.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategorieDto>> GetById(Guid id)
    {
        var item = await _db.Categories
            .Include(c => c.Formations).ThenInclude(f => f.Formateur)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
        return item is null ? NotFound() : Ok(item.ToDto());
    }

    /// <summary>Create a category.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CategorieDto>> Create(CategorieInput input)
    {
        var entity = new Categorie
        {
            Name = input.Name,
            Description = input.Description ?? string.Empty,
            Icon = string.IsNullOrWhiteSpace(input.Icon) ? "school" : input.Icon,
            ColorHex = string.IsNullOrWhiteSpace(input.ColorHex) ? "#6366f1" : input.ColorHex
        };
        _db.Categories.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    /// <summary>Update a category.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CategorieDto>> Update(Guid id, CategorieInput input)
    {
        var entity = await _db.Categories.FindAsync(id);
        if (entity is null) return NotFound();

        entity.Name = input.Name;
        entity.Description = input.Description ?? entity.Description;
        if (!string.IsNullOrWhiteSpace(input.Icon)) entity.Icon = input.Icon;
        if (!string.IsNullOrWhiteSpace(input.ColorHex)) entity.ColorHex = input.ColorHex;

        await _db.SaveChangesAsync();
        return Ok(entity.ToDto());
    }

    /// <summary>Delete a category.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _db.Categories.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Categories.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
