namespace FormateurAI.Models;

/// <summary>
/// A running session (like a class group) of a formation. Many-to-many with users (learners).
/// </summary>
public class Session
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime EndDate { get; set; } = DateTime.UtcNow.AddDays(30);

    /// <summary>Completion progress, 0-100.</summary>
    public int Progress { get; set; }

    // ---- Relations ----
    public Guid FormationId { get; set; }
    public Formation? Formation { get; set; }

    public Guid? FormateurId { get; set; }
    public Formateur? Formateur { get; set; }

    public List<AppUser> Users { get; set; } = new();
}
