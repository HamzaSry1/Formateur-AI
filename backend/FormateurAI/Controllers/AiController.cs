using FormateurAI.Data;
using FormateurAI.DTOs;
using FormateurAI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormateurAI.Controllers;

/// <summary>
/// AI integration endpoints. The backend talks to Anam.ai / OpenAI and returns
/// plain JSON that Angular consumes directly.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize] // AI sessions/chat require sign-in (protects paid API usage)
public class AiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAiService _ai;

    public AiController(AppDbContext db, IAiService ai)
    {
        _db = db;
        _ai = ai;
    }

    /// <summary>
    /// Create an Anam.ai avatar session for a trainer (optionally scoped to a formation).
    /// Returns the session token + avatar config the front-end needs to embed the avatar.
    /// </summary>
    [HttpPost("session")]
    public async Task<ActionResult<AiSessionResponse>> CreateSession(AiSessionRequest request, CancellationToken ct)
    {
        var formateur = await _db.Formateurs.FindAsync(new object?[] { request.FormateurId }, ct);
        if (formateur is null) return NotFound($"Formateur {request.FormateurId} not found.");

        var formation = request.FormationId is null
            ? null
            : await _db.Formations.FindAsync(new object?[] { request.FormationId }, ct);

        return Ok(await _ai.CreateAvatarSessionAsync(formateur, formation, ct));
    }

    /// <summary>
    /// Ask a question to an AI trainer. Proxies OpenAI and returns the reply as JSON.
    /// </summary>
    [HttpPost("chat")]
    public async Task<ActionResult<AiChatResponse>> Chat(AiChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Message is required.");

        var formateur = await _db.Formateurs.FindAsync(new object?[] { request.FormateurId }, ct);
        if (formateur is null) return NotFound($"Formateur {request.FormateurId} not found.");

        var formation = request.FormationId is null
            ? null
            : await _db.Formations.FindAsync(new object?[] { request.FormationId }, ct);

        return Ok(await _ai.ChatAsync(formateur, request.Message, formation, ct));
    }
}
