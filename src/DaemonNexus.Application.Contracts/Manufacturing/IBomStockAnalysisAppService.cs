using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IBomStockAnalysisAppService : IApplicationService
{
    Task<BomStockAnalysisDto> GetAnalysisAsync(Guid bomId, decimal requiredQty = 1, Guid? warehouseId = null);
}
