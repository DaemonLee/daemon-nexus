using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IStockAgeingAppService : IApplicationService
{
    Task<StockAgeingReportDto> GetReportAsync(StockAgeingFilterDto input);
}
