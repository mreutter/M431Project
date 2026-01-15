using Schulnetz.Client.Models;
using Schulnetz.Shared.DTO.Subject;
using System.Net.Http.Json;

namespace Schulnetz.Client.Services;

/// <summary>
/// public class: Lookup SubjectId -> Designation.
/// </summary>
public class SubjectApi
{
    private readonly ApiClient _api;
    public SubjectApi(ApiClient api) => _api = api;

    public async Task<Dictionary<int, SubjectDto>> GetAllMapAsync()
    {
        await _api.AttachAuthAsync();
        var list = await _api.Http.GetFromJsonAsync<List<ApiWrap<SubjectDto>>>("api/Subject") ?? [];
        return list.ToDictionary(x => x.Id, x => x.Dto);
    }
}
