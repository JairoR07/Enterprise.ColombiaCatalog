using Enterprise.ColombiaCatalog.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace Enterprise.ColombiaCatalog.Services.Interfaces;

public interface IDepartmentSyncService
{
    Task<SyncResult> SyncAsync(CancellationToken ct = default);
}