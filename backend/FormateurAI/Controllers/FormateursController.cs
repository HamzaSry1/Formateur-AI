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
public class FormateursController : ControllerBase
{
    private readonly AppDbContext _db;
    public FormateursController(AppDbContext db) => _db = db;

    /// <summary>List all AI trainers with the courses they teach.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FormateurDto>>> GetAll()
    {
        var items = await _db.Formateurs
            .Include(f => f.Formations)
            .AsNoTracking()
            .ToListAsync();
        return Ok(items.Select(f => f.ToDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FormateurDto>> GetById(Guid id)
    {
        var item = await _db.Formateurs
            .Include(f => f.Formations)
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id);
        return item is null ? NotFound() : Ok(item.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FormateurDto>> Create(FormateurInput input)
    {
        var entity = new Formateur
        {
            Name = input.Name,
            Bio = input.Bio ?? string.Empty,
            Expertise = input.Expertise ?? string.Empty,
            AvatarId = input.AvatarId ?? string.Empty,
            AvatarModel = input.AvatarModel ?? string.Empty,
            VoiceId = input.VoiceId ?? string.Empty,
            LlmId = input.LlmId ?? "gpt-4o-mini",
            SystemPrompt = input.SystemPrompt ?? string.Empty,
            AvatarVideoUrl = input.AvatarVideoUrl ?? string.Empty
        };
        _db.Formateurs.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FormateurDto>> Update(Guid id, FormateurInput input)
    {
        var entity = await _db.Formateurs.Include(f => f.Formations).FirstOrDefaultAsync(f => f.Id == id);
        if (entity is null) return NotFound();

        entity.Name = input.Name;
        entity.Bio = input.Bio ?? entity.Bio;
        entity.Expertise = input.Expertise ?? entity.Expertise;
        entity.AvatarId = input.AvatarId ?? entity.AvatarId;
        entity.AvatarModel = input.AvatarModel ?? entity.AvatarModel;
        entity.VoiceId = input.VoiceId ?? entity.VoiceId;
        entity.LlmId = input.LlmId ?? entity.LlmId;
        entity.SystemPrompt = input.SystemPrompt ?? entity.SystemPrompt;
        entity.AvatarVideoUrl = input.AvatarVideoUrl ?? entity.AvatarVideoUrl;

        await _db.SaveChangesAsync();
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _db.Formateurs.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Formateurs.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
