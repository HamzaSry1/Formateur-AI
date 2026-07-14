using System.Security.Cryptography;
using System.Text;

namespace FormateurAI.Services;

/// <summary>
/// Issues and validates simple HMAC-signed opaque tokens: base64url(payload).base64url(sig)
/// where payload = "{userId}:{expiryUnix}". Lightweight stand-in for JWT (no package needed).
/// </summary>
public class TokenService
{
    private readonly byte[] _secret;
    private readonly TimeSpan _lifetime = TimeSpan.FromDays(7);

    public TokenService(IConfiguration config)
    {
        var secret = config["Auth:Secret"];
        if (string.IsNullOrWhiteSpace(secret))
            secret = "formateur-ai-dev-secret-change-me-please-0123456789";
        _secret = Encoding.UTF8.GetBytes(secret);
    }

    public string Create(Guid userId, bool isAdmin)
    {
        var expiry = DateTimeOffset.UtcNow.Add(_lifetime).ToUnixTimeSeconds();
        var payload = $"{userId}:{(isAdmin ? 1 : 0)}:{expiry}";
        return $"{Encode(payload)}.{Sign(payload)}";
    }

    public bool TryValidate(string? token, out Guid userId, out bool isAdmin)
    {
        userId = Guid.Empty;
        isAdmin = false;
        if (string.IsNullOrWhiteSpace(token)) return false;

        var parts = token.Split('.', 2);
        if (parts.Length != 2) return false;

        var payload = Decode(parts[0]);
        if (payload is null || !FixedEquals(parts[1], Sign(payload))) return false;

        var fields = payload.Split(':');
        if (fields.Length != 3 || !Guid.TryParse(fields[0], out userId)) return false;
        isAdmin = fields[1] == "1";
        if (!long.TryParse(fields[2], out var exp)) return false;

        return DateTimeOffset.UtcNow.ToUnixTimeSeconds() <= exp;
    }

    private string Sign(string payload)
    {
        using var hmac = new HMACSHA256(_secret);
        return Base64Url(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));
    }

    private static string Encode(string value) => Base64Url(Encoding.UTF8.GetBytes(value));

    private static string? Decode(string value)
    {
        try
        {
            var padded = value.Replace('-', '+').Replace('_', '/');
            padded = padded.PadRight(padded.Length + (4 - padded.Length % 4) % 4, '=');
            return Encoding.UTF8.GetString(Convert.FromBase64String(padded));
        }
        catch { return null; }
    }

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static bool FixedEquals(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
