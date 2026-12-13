using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IWarehouseWiseStockBalanceAppService : IApplicationService
{
    Task<WarehouseWiseStockBalanceReportDto> GetReportAsync(WarehouseWiseStockBalanceFilterDto input);
}
