using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IPendingSoItemsForPurchaseRequestAppService : IApplicationService
{
    Task<PendingSoItemsForPurchaseRequestReportDto> GetReportAsync(PendingSoItemsForPurchaseRequestRequestDto input);
}
