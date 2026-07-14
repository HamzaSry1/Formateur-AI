namespace FormateurAI.Models;

/// <summary>
/// A learning category (e.g. Marketing digital, Software development, Network &amp; security, Finance).
/// One category groups many formations.
/// </summary>
public class Categorie
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>Material icon name used by the UI (e.g. "campaign", "code").</summary>
    public string Icon { get; set; } = "school";

    /// <summary>Accent colour (hex) used for gradients / banners on the front-end.</summary>
    public string ColorHex { get; set; } = "#6366f1";

    public List<Formation> Formations { get; set; } = new();
}
