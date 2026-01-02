using Microsoft.JSInterop;

namespace Schulnetz.Client.Auth;

/// <summary>
/// public: Verwaltet den JWT Token im Browser-LocalStorage.
/// </summary>
public class TokenStorage
{
    private const string Key = "schulnetz.jwt";
    private readonly IJSRuntime _js;

    public TokenStorage(IJSRuntime js) => _js = js;

    public ValueTask SetTokenAsync(string token)
        => _js.InvokeVoidAsync("localStorage.setItem", Key, token);

    public ValueTask<string?> GetTokenAsync()
        => _js.InvokeAsync<string?>("localStorage.getItem", Key);

    public ValueTask RemoveTokenAsync()
        => _js.InvokeVoidAsync("localStorage.removeItem", Key);
}
