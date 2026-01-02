using System.Net.Http.Json;
using Schulnetz.Shared.DTO.Auth;

namespace Schulnetz.Client.Services;

/// <summary>
/// public: HTTP-Client Wrapper für Auth-Endpunkte.
/// </summary>
public class AuthApi
{
    private readonly HttpClient _http;

    public AuthApi(HttpClient http) => _http = http;

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Auth", dto);
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<LoginResponseDto>();
    }

    public async Task<bool> RegisterTeacherAsync(RegisterTeacherRequestDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Auth/RegisterTeacher", dto);
        return res.IsSuccessStatusCode;
    }

    public async Task<CreateTeacherInviteResponseDto?> InviteTeacherAsync(CreateTeacherInviteRequestDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Auth/InviteTeacher", dto);
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<CreateTeacherInviteResponseDto>();
    }
}
