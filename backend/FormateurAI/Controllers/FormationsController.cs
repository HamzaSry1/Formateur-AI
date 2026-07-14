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
public class FormationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public FormationsController(AppDbContext db) => _db = db;

    /// <summary>List all formations (with category, trainer and sessions).</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FormationDto>>> GetAll([FromQuery] Guid? categorieId)
    {
        var query = _db.Formations
            .Include(f => f.Categorie)
            .Include(f => f.Formateur)
            .Include(f => f.Sessions).ThenInclude(s => s.Users)
            .AsNoTracking()
            .AsQueryable();

        if (categorieId is not null)
            query = query.Where(f => f.CategorieId == categorieId);

        var items = await query.ToListAsync();
        return Ok(items.Select(f => f.ToDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FormationDto>> GetById(Guid id)
    {
        var item = await _db.Formations
            .Include(f => f.Categorie)
            .Include(f => f.Formateur)
            .Include(f => f.Sessions).ThenInclude(s => s.Users)
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id);
        return item is null ? NotFound() : Ok(item.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FormationDto>> Create(FormationInput input)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == input.CategorieId))
            return BadRequest($"Category {input.CategorieId} does not exist.");

        var entity = new Formation
        {
            Title = input.Title,
            Description = input.Description ?? string.Empty,
            Difficulty = input.Difficulty ?? "Beginner",
            DurationHours = input.DurationHours,
            Objectives = input.Objectives ?? new(),
            Technologies = input.Technologies ?? new(),
            Prerequisites = input.Prerequisites ?? new(),
            CategorieId = input.CategorieId,
            FormateurId = input.FormateurId
        };
        _db.Formations.Add(entity);
        await _db.SaveChangesAsync();

        var created = await _db.Formations
            .Include(f => f.Categorie).Include(f => f.Formateur).Include(f => f.Sessions)
            .FirstAsync(f => f.Id == entity.Id);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, created.ToDto());
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FormationDto>> Update(Guid id, FormationInput input)
    {
        var entity = await _db.Formations
            .Include(f => f.Categorie).Include(f => f.Formateur).Include(f => f.Sessions)
            .FirstOrDefaultAsync(f => f.Id == id);
        if (entity is null) return NotFound();

        entity.Title = input.Title;
        entity.Description = input.Description ?? entity.Description;
        entity.Difficulty = input.Difficulty ?? entity.Difficulty;
        entity.DurationHours = input.DurationHours;
        if (input.Objectives is not null) entity.Objectives = input.Objectives;
        if (input.Technologies is not null) entity.Technologies = input.Technologies;
        if (input.Prerequisites is not null) entity.Prerequisites = input.Prerequisites;
        entity.CategorieId = input.CategorieId;
        entity.FormateurId = input.FormateurId;

        await _db.SaveChangesAsync();
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _db.Formations.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Formations.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Assign an AI trainer to a formation.</summary>
    [HttpPost("{id:guid}/assign-formateur/{formateurId:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignFormateur(Guid id, Guid formateurId)
    {
        var formation = await _db.Formations.FindAsync(id);
        if (formation is null) return NotFound($"Formation {id} not found.");

        if (!await _db.Formateurs.AnyAsync(f => f.Id == formateurId))
            return NotFound($"Formateur {formateurId} not found.");

        formation.FormateurId = formateurId;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
