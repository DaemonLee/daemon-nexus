using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface ISerialAndBatchWiseStockBalanceAppService : IApplicationService
{
    Task<SerialAndBatchWiseStockBalanceReportDto> GetReportAsync(SerialAndBatchWiseStockBalanceFilterDto input);
}
