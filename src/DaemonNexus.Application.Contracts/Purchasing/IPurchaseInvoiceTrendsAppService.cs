using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface IPurchaseInvoiceTrendsAppService : IApplicationService
{
    Task<PurchaseInvoiceTrendsReportDto> GetReportAsync(PurchaseInvoiceTrendsRequestDto input);
}
