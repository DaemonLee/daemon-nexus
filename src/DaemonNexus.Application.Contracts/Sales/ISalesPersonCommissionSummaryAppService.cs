using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ISalesPersonCommissionSummaryAppService : IApplicationService
{
    Task<SalesPersonCommissionSummaryReportDto> GetReportAsync(GetSalesPersonCommissionSummaryInput input);
}
