using System.Net.Http.Json;
using Schulnetz.Client.Models;
using Schulnetz.Shared.DTO.SubjectAttendance;

namespace Schulnetz.Client.Services;

/// <summary>
/// public class: liefert SubjectAttendance als {id,dto}.
/// </summary>
public class SubjectAttendanceApi
{
    private readonly ApiClient _api;
    public SubjectAttendanceApi(ApiClient api) => _api = api;

    public async Task<List<ApiWrap<SubjectAttendanceDto>>> GetAllAsync()
    {
        await _api.AttachAuthAsync();
        return await _api.Http.GetFromJsonAsync<List<ApiWrap<SubjectAttendanceDto>>>("api/SubjectAttendance") ?? [];
    }
}
