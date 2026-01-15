using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace Schulnetz.Client.Auth;

/// <summary>
/// public: AuthenticationStateProvider liest den JWT aus LocalStorage und erstellt Claims.
/// </summary>
public class JwtAuthStateProvider : AuthenticationStateProvider
{
    private readonly TokenStorage _tokenStorage;

    public JwtAuthStateProvider(TokenStorage tokenStorage)
        => _tokenStorage = tokenStorage;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _tokenStorage.GetTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        var identity = new ClaimsIdentity(ParseClaimsFromJwt(token), authenticationType: "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    /// <summary>
    /// public: Nach Login/Logout UI aktualisieren.
    /// </summary>
    public void NotifyAuthStateChanged()
        => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    private static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var parts = jwt.Split('.');
        if (parts.Length != 3) return Array.Empty<Claim>();

        var payload = parts[1];
        var jsonBytes = ParseBase64WithoutPadding(payload);
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes) ?? new();

        var claims = new List<Claim>();
        foreach (var kvp in keyValuePairs)
        {
            var key = kvp.Key;
            var value = kvp.Value?.ToString() ?? "";

            // Rolle kommt  als Microsoft-URI Claim:
            // "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
            // Diese muss zu ClaimTypes.Role gemappt werden, damit IsInRole(...) funktioniert.
            if (key.Equals(ClaimTypes.Role, StringComparison.OrdinalIgnoreCase) ||
                key.EndsWith("/role", StringComparison.OrdinalIgnoreCase) ||
                key.Equals("role", StringComparison.OrdinalIgnoreCase) ||
                key.Equals("roles", StringComparison.OrdinalIgnoreCase))
            {
                claims.Add(new Claim(ClaimTypes.Role, value));
                continue;
            }

            claims.Add(new Claim(key, value));
        }

        return claims;
    }

    private static byte[] ParseBase64WithoutPadding(string base64)
    {
        base64 = base64.Replace('-', '+').Replace('_', '/');
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }

    public void NotifyAuthChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

}
