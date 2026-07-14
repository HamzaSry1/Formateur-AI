namespace FormateurAI.Models;

/// <summary>
/// A learner. Enrolled into sessions (many-to-many).
/// </summary>
public class AppUser
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    /// <summary>Optional avatar URL / initials seed used by the front-end.</summary>
    public string? AvatarUrl { get; set; }

    /// <summary>PBKDF2 password hash ("salt.hash"). Null for users that can't sign in.</summary>
    public string? PasswordHash { get; set; }

    /// <summary>Grants access to the admin panel / management endpoints.</summary>
    public bool IsAdmin { get; set; }

    public List<Session> Sessions { get; set; } = new();
}
