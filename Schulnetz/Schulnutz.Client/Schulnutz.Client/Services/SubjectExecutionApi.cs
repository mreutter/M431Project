using System.Net.Http.Json;
using Schulnetz.Client.Models;
using Schulnetz.Shared.DTO.SubjectExecution;

namespace Schulnetz.Client.Services;

/// <summary>
/// public class: liefert Module (SubjectExecutions) des Teachers.
/// </summary>
public class SubjectExecutionApi
{
    private readonly ApiClient _api;
    public SubjectExecutionApi(ApiClient api) => _api = api;

    public async Task<List<ApiWrap<SubjectExecutionDto>>> GetByTeacherIdAsync(int teacherId)
    {
        await _api.AttachAuthAsync();
        return await _api.Http.GetFromJsonAsync<List<ApiWrap<SubjectExecutionDto>>>($"api/SubjectExecution/ByTeacherId/{teacherId}") ?? [];
    }
}
