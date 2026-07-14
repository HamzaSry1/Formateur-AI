namespace FormateurAI.DTOs;

// ---------------- Lightweight summaries (no back-references) ----------------
public record CategorieSummaryDto(Guid Id, string Name, string Icon, string ColorHex);

public record FormateurSummaryDto(Guid Id, string Name, string AvatarModel, string Expertise, string AvatarVideoUrl);

public record FormationSummaryDto(
    Guid Id, string Title, string Description, string Difficulty, int DurationHours,
    Guid CategorieId, Guid? FormateurId);

public record SessionSummaryDto(
    Guid Id, string Title, DateTime StartDate, DateTime EndDate, int Progress,
    Guid FormationId, int UserCount);

public record UserSummaryDto(Guid Id, string UserName, string Email, string? AvatarUrl);

// ---------------- Full read DTOs ----------------
public record CategorieDto(
    Guid Id, string Name, string Description, string Icon, string ColorHex,
    int FormationCount, List<FormationSummaryDto> Formations);

public record FormateurDto(
    Guid Id, string Name, string Bio, string Expertise,
    string AvatarId, string AvatarModel, string VoiceId, string LlmId, string SystemPrompt,
    string AvatarVideoUrl,
    List<FormationSummaryDto> Formations);

public record FormationDto(
    Guid Id, string Title, string Description, string Difficulty, int DurationHours,
    List<string> Objectives, List<string> Technologies, List<string> Prerequisites,
    Guid CategorieId, CategorieSummaryDto? Categorie,
    Guid? FormateurId, FormateurSummaryDto? Formateur,
    List<SessionSummaryDto> Sessions);

public record SessionDto(
    Guid Id, string Title, DateTime StartDate, DateTime EndDate, int Progress,
    Guid FormationId, string FormationTitle,
    Guid? FormateurId, FormateurSummaryDto? Formateur,
    List<UserSummaryDto> Users);

public record UserDto(
    Guid Id, string UserName, string Email, string? AvatarUrl, bool IsAdmin,
    List<SessionSummaryDto> Sessions);

// ---------------- Write / input DTOs ----------------
public record CategorieInput(string Name, string? Description, string? Icon, string? ColorHex);

public record FormateurInput(
    string Name, string? Bio, string? Expertise,
    string? AvatarId, string? AvatarModel, string? VoiceId, string? LlmId, string? SystemPrompt,
    string? AvatarVideoUrl);

public record FormationInput(
    string Title, string? Description, string? Difficulty, int DurationHours,
    List<string>? Objectives, List<string>? Technologies, List<string>? Prerequisites,
    Guid CategorieId, Guid? FormateurId);

public record SessionInput(
    string Title, Guid FormationId, Guid? FormateurId,
    DateTime? StartDate, DateTime? EndDate, int Progress);

public record UserInput(string UserName, string Email, string? AvatarUrl);

// ---------------- Auth DTOs ----------------
public record RegisterInput(string UserName, string Email, string Password);

public record LoginInput(string Email, string Password);

public record AuthResponse(string Token, UserDto User);

// ---------------- AI (Anam.ai / OpenAI) DTOs ----------------
public record AiSessionRequest(Guid FormateurId, Guid? FormationId);

public record AiSessionResponse(
    string SessionToken, string AvatarId, string AvatarModel, string VoiceId,
    string LlmId, string SystemPrompt, string Provider, bool Mocked);

public record AiChatRequest(Guid FormateurId, string Message, Guid? FormationId);

public record AiChatResponse(string Reply, string Provider, bool Mocked);
