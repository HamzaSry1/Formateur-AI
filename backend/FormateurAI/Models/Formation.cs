namespace FormateurAI.Models;

/// <summary>
/// A course / formation belonging to one category and (optionally) taught by an AI trainer.
/// </summary>
public class Formation
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>Beginner | Intermediate | Advanced.</summary>
    public string Difficulty { get; set; } = "Beginner";

    public int DurationHours { get; set; }

    // ---- List fields persisted as JSON (see AppDbContext value converters) ----
    public List<string> Objectives { get; set; } = new();
    public List<string> Technologies { get; set; } = new();
    public List<string> Prerequisites { get; set; } = new();

    // ---- Relations ----
    public Guid CategorieId { get; set; }
    public Categorie? Categorie { get; set; }

    public Guid? FormateurId { get; set; }
    public Formateur? Formateur { get; set; }

    public List<Session> Sessions { get; set; } = new();
}
