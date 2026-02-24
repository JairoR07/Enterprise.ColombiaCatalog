using System.Text.Json;
using Enterprise.ColombiaCatalog.Models;
using Enterprise.ColombiaCatalog.Services.Interfaces;

namespace Enterprise.ColombiaCatalog.Infrastructure.External;

public class ApiColombiaClient : IApiColombiaClient
{
    private readonly HttpClient _http;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiColombiaClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<RegionApiDto>> GetRegionsAsync(CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync("api/v1/Region", ct);
        resp.EnsureSuccessStatusCode();

        var stream = await resp.Content.ReadAsStreamAsync(ct);

        return (await JsonSerializer.DeserializeAsync<List<RegionApiDto>>(stream, JsonOptions, ct))
               ?? new List<RegionApiDto>();
    }

    public async Task<RegionApiDto?> GetRegionByIdAsync(int id, CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync($"api/v1/Region/{id}", ct);
        if (!resp.IsSuccessStatusCode)
            return null;

        var stream = await resp.Content.ReadAsStreamAsync(ct);

        return await JsonSerializer.DeserializeAsync<RegionApiDto>(stream, JsonOptions, ct);
    }

    public async Task<List<DepartmentApiDto>> GetDepartmentsAsync(CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync("api/v1/Department", ct);
        resp.EnsureSuccessStatusCode();

        var stream = await resp.Content.ReadAsStreamAsync(ct);

        return (await JsonSerializer.DeserializeAsync<List<DepartmentApiDto>>(stream, JsonOptions, ct))
               ?? new List<DepartmentApiDto>();
    }

    
}