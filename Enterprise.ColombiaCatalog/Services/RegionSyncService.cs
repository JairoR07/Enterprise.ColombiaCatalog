using Enterprise.ColombiaCatalog.Application.Interfaces;
using Enterprise.ColombiaCatalog.Data;
using Enterprise.ColombiaCatalog.Entities;
using Enterprise.ColombiaCatalog.Models;
using Enterprise.ColombiaCatalog.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Enterprise.ColombiaCatalog.Services
{
    public class RegionSyncService : IRegionSyncService
    {
        private readonly AppDbContext _context;
        private readonly IApiColombiaClient _apiClient;

        public RegionSyncService(AppDbContext context, IApiColombiaClient apiClient)
        {
            _context = context;
            _apiClient = apiClient;
        }

        public async Task SyncRegionsAsync(CancellationToken cancellationToken = default)
        {
            //Consumir API externa a través del cliente consolidado
            var regionsFromApi = await _apiClient.GetRegionsAsync(cancellationToken);

            if (regionsFromApi == null || !regionsFromApi.Any())
                return;

            //Traer regiones existentes en memoria (optimiza consultas)
            var existingRegions = await _context.Regions
                .ToDictionaryAsync(r => r.Id, cancellationToken);

            foreach (var region in regionsFromApi)
            {
                if (existingRegions.TryGetValue(region.Id, out var existing))
                {
                    // UPDATE
                    existing.Name = region.Name ?? string.Empty;
                    existing.Description = region.Description;
                    existing.SyncedAtUtc = DateTime.UtcNow;
                }
                else
                {
                    // INSERT
                    var newRegion = new Region
                    {
                        Id = region.Id,
                        Name = region.Name ?? string.Empty,
                        Description = region.Description,
                        SyncedAtUtc = DateTime.UtcNow
                    };

                    _context.Regions.Add(newRegion);
                }
            }

            //Guardar cambios
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task SyncRegionAsync(int id, CancellationToken cancellationToken = default)
        {
            var region = await _apiClient.GetRegionByIdAsync(id, cancellationToken);

            if (region == null)
                return;

            var existing = await _context.Regions.FindAsync(new object[] { id }, cancellationToken);

            if (existing != null)
            {
                existing.Name = region.Name ?? string.Empty;
                existing.Description = region.Description;
                existing.SyncedAtUtc = DateTime.UtcNow;
            }
            else
            {
                var newRegion = new Region
                {
                    Id = region.Id,
                    Name = region.Name ?? string.Empty,
                    Description = region.Description,
                    SyncedAtUtc = DateTime.UtcNow
                };

                _context.Regions.Add(newRegion);
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}