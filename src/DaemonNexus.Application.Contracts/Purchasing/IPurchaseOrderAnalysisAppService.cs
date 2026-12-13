using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface IPurchaseOrderAnalysisAppService : IApplicationService
{
    Task<PurchaseOrderAnalysisReportDto> GetAnalysisAsync(GetPurchaseOrderAnalysisDto input);
}
