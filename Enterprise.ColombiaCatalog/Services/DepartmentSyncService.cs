using Enterprise.ColombiaCatalog.Data;
using Enterprise.ColombiaCatalog.Entities;
using Enterprise.ColombiaCatalog.Services.Interfaces;
using Enterprise.ColombiaCatalog.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Enterprise.ColombiaCatalog.Services;

public class DepartmentSyncService : IDepartmentSyncService
{
    private readonly AppDbContext _db;
    private readonly IApiColombiaClient _apiClient;

    public DepartmentSyncService(
        AppDbContext db,
        IApiColombiaClient apiClient)
    {
        _db = db;
        _apiClient = apiClient;
    }

    public async Task<SyncResult> SyncAsync(CancellationToken ct = default)
    {
        var result = new SyncResult();

        var departmentsFromApi = await _apiClient.GetDepartmentsAsync(ct);
        result.TotalFromApi = departmentsFromApi.Count;

        // Traer departamentos actuales de BD
        var existingDepartments = await _db.Departments
            .ToDictionaryAsync(d => d.Id, ct);

        foreach (var apiDept in departmentsFromApi)
        {
            if (existingDepartments.TryGetValue(apiDept.Id, out var existing))
            {
                existing.Name = apiDept.Name ?? string.Empty;
                existing.Description = apiDept.Description;
                existing.CityCapitalId = apiDept.CityCapitalId;
                existing.Municipalities = apiDept.Municipalities;
                existing.Surface = apiDept.Surface;
                existing.Population = apiDept.Population;
                existing.PhonePrefix = apiDept.PhonePrefix;
                existing.CountryId = apiDept.CountryId;
                existing.RegionId = apiDept.RegionId;

                existing.SyncedAtUtc = DateTime.UtcNow;

                result.Updated++;
            }
            else
            {
                var newDept = new Department
                {
                    Id = apiDept.Id,
                    Name = apiDept.Name ?? string.Empty,
                    Description = apiDept.Description,
                    CityCapitalId = apiDept.CityCapitalId,
                    Municipalities = apiDept.Municipalities,
                    Surface = apiDept.Surface,
                    Population = apiDept.Population,
                    PhonePrefix = apiDept.PhonePrefix,
                    CountryId = apiDept.CountryId,
                    RegionId = apiDept.RegionId,
                    SyncedAtUtc = DateTime.UtcNow
                };

                await _db.Departments.AddAsync(newDept, ct);
                result.Inserted++;
            }
        }

        await _db.SaveChangesAsync(ct);

        return result;
    }
}