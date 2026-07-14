namespace FormateurAI.Models;

/// <summary>
/// An AI trainer ("Formateur IA"). Rendered as an Anam.ai avatar on the front-end.
/// Holds the configuration needed to spin up the external avatar session.
/// </summary>
public class Formateur
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    /// <summary>Human-readable biography shown on the trainer card.</summary>
    public string Bio { get; set; } = string.Empty;

    /// <summary>Comma-separated areas of expertise (kept simple for SQLite).</summary>
    public string Expertise { get; set; } = string.Empty;

    // ---- Anam.ai / LLM integration fields ----
    public string AvatarId { get; set; } = string.Empty;
    public string AvatarModel { get; set; } = string.Empty;
    public string VoiceId { get; set; } = string.Empty;
    public string LlmId { get; set; } = string.Empty;

    /// <summary>URL of the AI avatar video stream/clip shown for this trainer.</summary>
    public string AvatarVideoUrl { get; set; } = string.Empty;

    /// <summary>System prompt injected into the AI trainer persona.</summary>
    public string SystemPrompt { get; set; } = string.Empty;

    public List<Formation> Formations { get; set; } = new();
    public List<Session> Sessions { get; set; } = new();
}
