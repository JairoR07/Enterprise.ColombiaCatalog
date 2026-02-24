using Enterprise.ColombiaCatalog.Application.Interfaces;
using Enterprise.ColombiaCatalog.Data;
using Enterprise.ColombiaCatalog.Services;
using Enterprise.ColombiaCatalog.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Enterprise.ColombiaCatalog.Controllers;

[ApiController]
[Route("api/regions")]
public class RegionsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IRegionSyncService _sync;

    public RegionsController(AppDbContext db, IRegionSyncService sync)
    {
        _db = db;
        _sync = sync;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var regions = await _db.Regions
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .ToListAsync();

        return Ok(regions);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var region = await _db.Regions
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        return region is null ? NotFound() : Ok(region);
    }

    [HttpPost("sync")]
    public async Task<IActionResult> Sync(CancellationToken ct)
    {
        await _sync.SyncRegionsAsync(ct);
        return Ok(new { message = "Regiones sincronizadas correctamente" });
    }

    [HttpPost("sync/{id:int}")]
    public async Task<IActionResult> SyncById(int id, CancellationToken ct)
    {
        await _sync.SyncRegionAsync(id, ct);
        return Ok(new { message = $"Región {id} sincronizada correctamente" });
    }
}