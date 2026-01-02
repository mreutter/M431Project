using Schulnetz.Client.Models;
using Schulnetz.Shared.DTO.Student;
using System.Net.Http.Json;

namespace Schulnetz.Client.Services;

/// <summary>
/// public class: Lookup StudentId -> Name.
/// </summary>
public class StudentApi
{
    private readonly ApiClient _api;
    public StudentApi(ApiClient api) => _api = api;

    public async Task<Dictionary<int, StudentDto>> GetAllMapAsync()
    {
        await _api.AttachAuthAsync();
        var list = await _api.Http.GetFromJsonAsync<List<ApiWrap<StudentDto>>>("api/Student") ?? [];
        return list.ToDictionary(x => x.Id, x => x.Dto);
    }
}
