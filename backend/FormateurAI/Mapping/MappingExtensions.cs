using FormateurAI.DTOs;
using FormateurAI.Models;

namespace FormateurAI.Mapping;

/// <summary>
/// Entity -> DTO projections. Keeps controllers thin and JSON output cycle-free.
/// </summary>
public static class MappingExtensions
{
    public static CategorieSummaryDto ToSummary(this Categorie c) =>
        new(c.Id, c.Name, c.Icon, c.ColorHex);

    public static FormateurSummaryDto ToSummary(this Formateur f) =>
        new(f.Id, f.Name, f.AvatarModel, f.Expertise, f.AvatarVideoUrl);

    public static FormationSummaryDto ToSummary(this Formation f) =>
        new(f.Id, f.Title, f.Description, f.Difficulty, f.DurationHours, f.CategorieId, f.FormateurId);

    public static SessionSummaryDto ToSummary(this Session s) =>
        new(s.Id, s.Title, s.StartDate, s.EndDate, s.Progress, s.FormationId, s.Users?.Count ?? 0);

    public static UserSummaryDto ToSummary(this AppUser u) =>
        new(u.Id, u.UserName, u.Email, u.AvatarUrl);

    public static CategorieDto ToDto(this Categorie c) => new(
        c.Id, c.Name, c.Description, c.Icon, c.ColorHex,
        c.Formations?.Count ?? 0,
        c.Formations?.Select(f => f.ToSummary()).ToList() ?? new());

    public static FormateurDto ToDto(this Formateur f) => new(
        f.Id, f.Name, f.Bio, f.Expertise,
        f.AvatarId, f.AvatarModel, f.VoiceId, f.LlmId, f.SystemPrompt,
        f.AvatarVideoUrl,
        f.Formations?.Select(x => x.ToSummary()).ToList() ?? new());

    public static FormationDto ToDto(this Formation f) => new(
        f.Id, f.Title, f.Description, f.Difficulty, f.DurationHours,
        f.Objectives, f.Technologies, f.Prerequisites,
        f.CategorieId, f.Categorie?.ToSummary(),
        f.FormateurId, f.Formateur?.ToSummary(),
        f.Sessions?.Select(s => s.ToSummary()).ToList() ?? new());

    public static SessionDto ToDto(this Session s) => new(
        s.Id, s.Title, s.StartDate, s.EndDate, s.Progress,
        s.FormationId, s.Formation?.Title ?? string.Empty,
        s.FormateurId, s.Formateur?.ToSummary(),
        s.Users?.Select(u => u.ToSummary()).ToList() ?? new());

    public static UserDto ToDto(this AppUser u) => new(
        u.Id, u.UserName, u.Email, u.AvatarUrl, u.IsAdmin,
        u.Sessions?.Select(s => s.ToSummary()).ToList() ?? new());
}
