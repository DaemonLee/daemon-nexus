using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ISalesPaymentSummaryAppService : IApplicationService
{
    Task<SalesPaymentSummaryReportDto> GetReportAsync(SalesPaymentSummaryFilterDto input);
}
