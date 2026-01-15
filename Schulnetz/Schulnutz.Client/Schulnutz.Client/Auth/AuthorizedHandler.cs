using System.Net.Http.Headers;

namespace Schulnetz.Client.Auth;

/// <summary>
/// public: HttpMessageHandler, der automatisch den Bearer Token an Requests anhängt.
/// </summary>
public class AuthorizedHandler : DelegatingHandler
{
    private readonly TokenStorage _tokenStorage;

    public AuthorizedHandler(TokenStorage tokenStorage)
        => _tokenStorage = tokenStorage;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _tokenStorage.GetTokenAsync();

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
