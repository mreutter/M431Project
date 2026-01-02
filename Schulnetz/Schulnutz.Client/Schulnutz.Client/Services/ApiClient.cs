using System.Net.Http.Headers;
using Schulnetz.Client.Auth;

namespace Schulnetz.Client.Services;

/// <summary>
/// public: Basis-API-Client, der JWT automatisch an HttpClient hängt.
/// </summary>
public class ApiClient
{
    private readonly HttpClient _http;
    private readonly TokenStorage _token;

    public ApiClient(HttpClient http, TokenStorage token)
    {
        _http = http;
        _token = token;
    }

    public HttpClient Http => _http;

    /// <summary>
    /// public: Fügt Authorization Header hinzu (Bearer Token).
    /// </summary>
    public async Task AttachAuthAsync()
    {
        var token = await _token.GetTokenAsync();

        if (!string.IsNullOrWhiteSpace(token))
        {
            _http.DefaultRequestHeaders.Authorization =
                 new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }
}
