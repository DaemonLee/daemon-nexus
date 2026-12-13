using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IStockValuationSummaryAppService : IApplicationService
{
    Task<StockValuationSummaryDto> GetSummaryAsync(Guid companyId, Guid? warehouseId = null);
}
