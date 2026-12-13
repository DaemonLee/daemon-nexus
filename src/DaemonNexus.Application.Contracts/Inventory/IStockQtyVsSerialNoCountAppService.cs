using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IStockQtyVsSerialNoCountAppService : IApplicationService
{
    Task<StockQtyVsSerialNoCountReportDto> GetReportAsync(StockQtyVsSerialNoCountFilterDto input);
    Task<SyncSerialNoStatusResultDto> SyncSerialNoStatusAsync(SyncSerialNoStatusInputDto input);
}
