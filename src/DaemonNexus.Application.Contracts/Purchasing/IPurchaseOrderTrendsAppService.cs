using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface IPurchaseOrderTrendsAppService : IApplicationService
{
    Task<PurchaseOrderTrendsReportDto> GetReportAsync(PurchaseOrderTrendsRequestDto input);
}
