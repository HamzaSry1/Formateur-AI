using FormateurAI.DTOs;
using FormateurAI.Models;

namespace FormateurAI.Services;

/// <summary>
/// Bridges the app to external AI providers (Anam.ai avatar sessions + OpenAI chat).
/// Falls back to deterministic mock data when no API keys are configured so the
/// front-end always has something to consume.
/// </summary>
public interface IAiService
{
    Task<AiSessionResponse> CreateAvatarSessionAsync(Formateur formateur, Formation? formation, CancellationToken ct = default);
    Task<AiChatResponse> ChatAsync(Formateur formateur, string message, Formation? formation, CancellationToken ct = default);
}
