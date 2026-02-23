using Enterprise.ColombiaCatalog.Application.Interfaces;
using Enterprise.ColombiaCatalog.Data;
using Enterprise.ColombiaCatalog.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Enterprise.ColombiaCatalog.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IDepartmentSyncService _sync;

    public DepartmentsController(AppDbContext db, IDepartmentSyncService sync)
    {
        _db = db;
        _sync = sync;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("by-region/{regionId:int}")]
    public async Task<IActionResult> GetByRegion(int regionId)
    {
        var list = await _db.Departments
            .AsNoTracking()
            .Where(d => d.RegionId == regionId)
            .OrderBy(d => d.Name)
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost("sync")]
    public async Task<IActionResult> Sync(CancellationToken ct)
    {
        var result = await _sync.SyncAsync(ct);
        return Ok(result);
    }
}