using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IInventoryAgingAppService : IApplicationService
{
    Task<InventoryAgingReportDto> GetReportAsync(InventoryAgingRequestDto input);
}
