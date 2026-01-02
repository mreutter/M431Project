using System.Net.Http.Json;
using Schulnetz.Client.Models;
using Schulnetz.Shared.DTO.AdjustAverageRequest;

namespace Schulnetz.Client.Services;

/// <summary>
/// public class: Prozess "Zeugnisnotenanpassung" (Modulnote).
/// </summary>
public class AverageAdjustRequestApi
{
    private readonly ApiClient _api;
    public AverageAdjustRequestApi(ApiClient api) => _api = api;

    public async Task<List<AverageAdjustRequestDto>> GetAllAsync()
    {
        await _api.AttachAuthAsync();
        return await _api.Http.GetFromJsonAsync<List<AverageAdjustRequestDto>>("api/AverageAdjustRequest") ?? [];
    }

    public async Task<AverageAdjustRequestDto?> GetByIdAsync(int id)
    {
        await _api.AttachAuthAsync();
        return await _api.Http.GetFromJsonAsync<AverageAdjustRequestDto>($"api/AverageAdjustRequest/{id}");
    }

    public async Task<int> CreateAsync(CreateAverageAdjustRequestDto dto)
    {
        await _api.AttachAuthAsync();
        var res = await _api.Http.PostAsJsonAsync("api/AverageAdjustRequest", dto);
        res.EnsureSuccessStatusCode();

        // Backend gibt CreatedAtAction(..., id) zurück – id steht im Body (int)
        return await res.Content.ReadFromJsonAsync<int>();
    }

    public async Task UpdateAsync(int id, UpdateAverageAdjustRequestDto dto)
    {
        await _api.AttachAuthAsync();
        var res = await _api.Http.PutAsJsonAsync($"api/AverageAdjustRequest?id={id}", dto);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        await _api.AttachAuthAsync();
        var res = await _api.Http.DeleteAsync($"api/AverageAdjustRequest?id={id}");
        res.EnsureSuccessStatusCode();
    }

    public async Task<List<ApiWrap<AverageAdjustRequestDto>>> GetPendingAsync()
    {
        await _api.AttachAuthAsync();
        return await _api.Http.GetFromJsonAsync<List<ApiWrap<AverageAdjustRequestDto>>>("api/AverageAdjustRequest/Pending") ?? [];
    }



    public async Task DecideAsync(int id, bool approve)
    {
        await _api.AttachAuthAsync();
        var res = await _api.Http.PostAsync($"api/AverageAdjustRequest/{id}/Decide?approve={approve}", null);
        res.EnsureSuccessStatusCode();
    }
}
