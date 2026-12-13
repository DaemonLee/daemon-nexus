using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IWarehouseWiseItemBalanceAgeAndValueAppService : IApplicationService
{
    Task<WarehouseWiseItemBalanceAgeAndValueReportDto> GetReportAsync(WarehouseWiseItemBalanceAgeAndValueFilterDto input);
}
