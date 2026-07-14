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
[Authorize] // user records require a signed-in caller
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) => _db = db;

    /// <summary>List all learners with the sessions they are enrolled in (admin only).</summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        // Note: no AsNoTracking() — the Sessions->Users include is a cycle,
        // which EF Core forbids in no-tracking queries.
        var items = await _db.Users
            .Include(u => u.Sessions).ThenInclude(s => s.Users)
            .ToListAsync();
        return Ok(items.Select(u => u.ToDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDto>> GetById(Guid id)
    {
        var item = await _db.Users
            .Include(u => u.Sessions).ThenInclude(s => s.Users)
            .FirstOrDefaultAsync(u => u.Id == id);
        return item is null ? NotFound() : Ok(item.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> Create(UserInput input)
    {
        var entity = new AppUser
        {
            UserName = input.UserName,
            Email = input.Email,
            AvatarUrl = input.AvatarUrl
        };
        _db.Users.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity.ToDto());
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> Update(Guid id, UserInput input)
    {
        var entity = await _db.Users.FindAsync(id);
        if (entity is null) return NotFound();

        entity.UserName = input.UserName;
        entity.Email = input.Email;
        entity.AvatarUrl = input.AvatarUrl ?? entity.AvatarUrl;

        await _db.SaveChangesAsync();
        return Ok(entity.ToDto());
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _db.Users.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Users.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
