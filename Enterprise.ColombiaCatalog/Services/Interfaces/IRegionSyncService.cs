using Enterprise.ColombiaCatalog.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace Enterprise.ColombiaCatalog.Application.Interfaces;

public interface IRegionSyncService
{
    Task SyncRegionsAsync(CancellationToken cancellationToken = default);
    Task SyncRegionAsync(int id, CancellationToken cancellationToken = default);
}