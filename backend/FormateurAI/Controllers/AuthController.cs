using FormateurAI.Data;
using FormateurAI.DTOs;
using FormateurAI.Mapping;
using FormateurAI.Models;
using FormateurAI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormateurAI.Controllers;

/// <summary>
/// Authentication backed by the Users table: register, login and "me".
/// Returns a signed token + the user DTO (never the password hash).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    /// <summary>Create a new learner account.</summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
            return BadRequest("Email and password are required.");

        var email = input.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == email))
            return Conflict("An account with this email already exists.");

        var user = new AppUser
        {
            UserName = string.IsNullOrWhiteSpace(input.UserName) ? email.Split('@')[0] : input.UserName.Trim(),
            Email = email,
            PasswordHash = PasswordHasher.Hash(input.Password),
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var full = await LoadUser(user.Id);
        return Ok(new AuthResponse(_tokens.Create(user.Id, user.IsAdmin), full!.ToDto()));
    }

    /// <summary>Sign in with email + password.</summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginInput input)
    {
        // The "email" field accepts either an email or a username (e.g. "admin").
        var id = (input.Email ?? string.Empty).Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(
            u => u.Email.ToLower() == id || u.UserName.ToLower() == id);

        if (user is null || !PasswordHasher.Verify(input.Password ?? string.Empty, user.PasswordHash))
            return Unauthorized("Invalid credentials.");

        var full = await LoadUser(user.Id);
        return Ok(new AuthResponse(_tokens.Create(user.Id, user.IsAdmin), full!.ToDto()));
    }

    /// <summary>Return the current user from the Bearer token.</summary>
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me()
    {
        var token = ExtractBearer();
        if (!_tokens.TryValidate(token, out var userId, out _))
            return Unauthorized();

        var user = await LoadUser(userId);
        return user is null ? Unauthorized() : Ok(user.ToDto());
    }

    private Task<AppUser?> LoadUser(Guid id) =>
        _db.Users.Include(u => u.Sessions).ThenInclude(s => s.Users).FirstOrDefaultAsync(u => u.Id == id);

    private string? ExtractBearer()
    {
        var header = Request.Headers.Authorization.ToString();
        return header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? header["Bearer ".Length..].Trim()
            : null;
    }
}
