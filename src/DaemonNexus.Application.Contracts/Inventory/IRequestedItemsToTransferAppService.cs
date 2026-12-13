using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IRequestedItemsToTransferAppService : IApplicationService
{
    Task<RequestedItemsToTransferReportDto> GetReportAsync(RequestedItemsToTransferFilterDto input);
}
