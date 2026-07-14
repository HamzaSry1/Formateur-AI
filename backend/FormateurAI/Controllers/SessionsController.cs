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
[Authorize] // sessions are for signed-in users only
public class SessionsController : ControllerBase
{
    private readonly AppDbContext _db;
    public SessionsController(AppDbContext db) => _db = db;

    private bool IsAdmin => User.IsInRole("Admin");

    /// <summary>Hide other learners' emails from non-admins.</summary>
    private SessionDto Sanitize(SessionDto dto) =>
        IsAdmin ? dto : dto with { Users = dto.Users.Select(u => u with { Email = "" }).ToList() };

    /// <summary>List all sessions with their enrolled learners.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetAll([FromQuery] Guid? formationId)
    {
        var query = _db.Sessions
            .Include(s => s.Formation)
            .Include(s => s.Formateur)
            .Include(s => s.Users)
            .AsNoTracking()
            .AsQueryable();

        if (formationId is not null)
            query = query.Where(s => s.FormationId == formationId);

        var items = await query.ToListAsync();
        return Ok(items.Select(s => Sanitize(s.ToDto())));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SessionDto>> GetById(Guid id)
    {
        var item = await _db.Sessions
            .Include(s => s.Formation)
            .Include(s => s.Formateur)
            .Include(s => s.Users)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
        return item is null ? NotFound() : Ok(Sanitize(item.ToDto()));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SessionDto>> Create(SessionInput input)
    {
        if (!await _db.Formations.AnyAsync(f => f.Id == input.FormationId))
            return BadRequest($"Formation {input.FormationId} does not exist.");

        var entity = new Session
        {
            Title = input.Title,
            FormationId = input.FormationId,
            FormateurId = input.FormateurId,
            StartDate = input.StartDate ?? DateTime.UtcNow,
            EndDate = input.EndDate ?? DateTime.UtcNow.AddDays(30),
            Progress = Math.Clamp(input.Progress, 0, 100)
        };
        _db.Sessions.Add(entity);
        await _db.SaveChangesAsync();

        var created = await _db.Sessions
            .Include(s => s.Formation).Include(s => s.Formateur).Include(s => s.Users)
            .FirstAsync(s => s.Id == entity.Id);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, created.ToDto());
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SessionDto>> Update(Guid id, SessionInput input)
    {
        var entity = await _db.Sessions
            .Include(s => s.Formation).Include(s => s.Formateur).Include(s => s.Users)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (entity is null) return NotFound();

        entity.Title = input.Title;
        entity.FormationId = input.FormationId;
        entity.FormateurId = input.FormateurId;
        if (input.StartDate is not null) entity.StartDate = input.StartDate.Value;
        if (input.EndDate is not null) entity.EndDate = input.EndDate.Value;
        entity.Progress = Math.Clamp(input.Progress, 0, 100);

        await _db.SaveChangesAsync();
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _db.Sessions.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Sessions.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Enroll a learner into a session.</summary>
    [HttpPost("{id:guid}/add-user/{userId:guid}")]
    public async Task<IActionResult> AddUser(Guid id, Guid userId)
    {
        var session = await _db.Sessions.Include(s => s.Users).FirstOrDefaultAsync(s => s.Id == id);
        if (session is null) return NotFound($"Session {id} not found.");

        var user = await _db.Users.FindAsync(userId);
        if (user is null) return NotFound($"User {userId} not found.");

        if (session.Users.Any(u => u.Id == userId))
            return NoContent(); // already enrolled - idempotent

        session.Users.Add(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Remove a learner from a session.</summary>
    [HttpDelete("{id:guid}/remove-user/{userId:guid}")]
    public async Task<IActionResult> RemoveUser(Guid id, Guid userId)
    {
        var session = await _db.Sessions.Include(s => s.Users).FirstOrDefaultAsync(s => s.Id == id);
        if (session is null) return NotFound($"Session {id} not found.");

        var user = session.Users.FirstOrDefault(u => u.Id == userId);
        if (user is null) return NoContent();

        session.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
