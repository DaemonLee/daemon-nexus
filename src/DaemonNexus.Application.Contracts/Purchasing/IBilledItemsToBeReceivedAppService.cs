using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface IBilledItemsToBeReceivedAppService : IApplicationService
{
    Task<BilledItemsToBeReceivedReportDto> GetReportAsync(GetBilledItemsToBeReceivedInput input);
}
