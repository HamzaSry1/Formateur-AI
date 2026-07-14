using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FormateurAI.DTOs;
using FormateurAI.Models;

namespace FormateurAI.Services;

public class AiService : IAiService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<AiService> _logger;

    public AiService(HttpClient http, IConfiguration config, ILogger<AiService> logger)
    {
        _http = http;
        _config = config;
        _logger = logger;
    }

    // ------------------------------------------------------------------
    // Anam.ai avatar session token
    // ------------------------------------------------------------------
    public async Task<AiSessionResponse> CreateAvatarSessionAsync(
        Formateur formateur, Formation? formation, CancellationToken ct = default)
    {
        var apiKey = _config["Anam:ApiKey"];
        var baseUrl = _config["Anam:BaseUrl"] ?? "https://api.anam.ai/v1";
        var systemPrompt = BuildSystemPrompt(formateur, formation);

        // No key -> return a deterministic mock session the front-end can still use.
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return new AiSessionResponse(
                SessionToken: $"mock-anam-token-{formateur.Id}",
                AvatarId: formateur.AvatarId,
                AvatarModel: formateur.AvatarModel,
                VoiceId: formateur.VoiceId,
                LlmId: formateur.LlmId,
                SystemPrompt: systemPrompt,
                Provider: "anam.ai (mock)",
                Mocked: true);
        }

        var payload = new
        {
            personaConfig = new
            {
                name = formateur.Name,
                avatarId = formateur.AvatarId,
                avatarModel = string.IsNullOrWhiteSpace(formateur.AvatarModel) ? "cara-4" : formateur.AvatarModel,
                voiceId = formateur.VoiceId,
                llmId = formateur.LlmId,
                systemPrompt,
                // Cap sessions so a free-tier avatar minute budget isn't drained.
                maxSessionLengthSeconds = 240
            }
        };
        var json = JsonSerializer.Serialize(payload);

        // Retry a few times: transient network blips to api.anam.ai would otherwise
        // drop the learner to the mock avatar even though the key is valid.
        const int maxAttempts = 3;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/auth/session-token");
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                req.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using var resp = await _http.SendAsync(req, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);

                if (resp.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(body);
                    var token = doc.RootElement.TryGetProperty("sessionToken", out var t)
                        ? t.GetString() ?? string.Empty
                        : body;
                    return new AiSessionResponse(token, formateur.AvatarId, formateur.AvatarModel,
                        formateur.VoiceId, formateur.LlmId, systemPrompt, "anam.ai", false);
                }

                _logger.LogWarning("Anam session-token failed ({Status}, attempt {Attempt}/{Max}): {Body}",
                    (int)resp.StatusCode, attempt, maxAttempts, body);

                // 4xx (bad key / invalid config) won't be fixed by retrying.
                if ((int)resp.StatusCode < 500) break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Anam session-token attempt {Attempt}/{Max} errored (transient?).", attempt, maxAttempts);
            }

            if (attempt < maxAttempts)
                await Task.Delay(400 * attempt, ct); // 400ms, 800ms backoff
        }

        // Every attempt failed -> deterministic mock so the UI still works.
        return new AiSessionResponse($"mock-anam-token-{formateur.Id}", formateur.AvatarId,
            formateur.AvatarModel, formateur.VoiceId, formateur.LlmId, systemPrompt,
            "anam.ai (mock/fallback)", true);
    }

    // ------------------------------------------------------------------
    // OpenAI chat completion (returned as JSON to Angular)
    // ------------------------------------------------------------------
    public async Task<AiChatResponse> ChatAsync(
        Formateur formateur, string message, Formation? formation, CancellationToken ct = default)
    {
        var apiKey = _config["OpenAI:ApiKey"];
        var baseUrl = _config["OpenAI:BaseUrl"] ?? "https://api.openai.com/v1";
        var model = _config["OpenAI:Model"] ?? "gpt-4o-mini";
        var systemPrompt = BuildSystemPrompt(formateur, formation);

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return new AiChatResponse(MockReply(formateur, message), "openai (mock)", true);
        }

        try
        {
            var payload = new
            {
                model,
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = message }
                }
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            using var resp = await _http.SendAsync(req, ct);
            var body = await resp.Content.ReadAsStringAsync(ct);
            resp.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(body);
            var reply = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;

            return new AiChatResponse(reply, "openai", false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "OpenAI chat failed, returning mock reply.");
            return new AiChatResponse(MockReply(formateur, message), "openai (mock/fallback)", true);
        }
    }

    // ------------------------------------------------------------------
    private static string BuildSystemPrompt(Formateur formateur, Formation? formation)
    {
        var sb = new StringBuilder(formateur.SystemPrompt);
        if (formation is not null)
        {
            sb.Append($"\n\nYou are currently teaching the course \"{formation.Title}\": {formation.Description}");
            if (formation.Objectives.Count > 0)
                sb.Append($"\nLearning objectives: {string.Join("; ", formation.Objectives)}.");
        }
        return sb.ToString();
    }

    private static string MockReply(Formateur formateur, string message) =>
        $"Hi, I'm {formateur.Name}, your AI trainer. You asked: \"{message}\". " +
        "This is a demo reply (no OpenAI key configured). Configure OpenAI:ApiKey in appsettings to get real answers.";
}
