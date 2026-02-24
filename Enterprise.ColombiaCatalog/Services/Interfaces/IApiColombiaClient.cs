using Enterprise.ColombiaCatalog.Models;

namespace Enterprise.ColombiaCatalog.Services.Interfaces;

public interface IApiColombiaClient
{
    Task<List<RegionApiDto>> GetRegionsAsync(CancellationToken ct = default);
    Task<RegionApiDto?> GetRegionByIdAsync(int id, CancellationToken ct = default);
    Task<List<DepartmentApiDto>> GetDepartmentsAsync(CancellationToken ct = default);
}