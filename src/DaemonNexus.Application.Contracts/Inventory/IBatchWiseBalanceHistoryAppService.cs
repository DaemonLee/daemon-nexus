using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IBatchWiseBalanceHistoryAppService : IApplicationService
{
    Task<BatchWiseBalanceHistoryReportDto> GetReportAsync(BatchWiseBalanceHistoryFilterDto input);
}
