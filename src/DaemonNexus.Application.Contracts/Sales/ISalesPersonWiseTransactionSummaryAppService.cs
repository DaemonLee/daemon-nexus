using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ISalesPersonWiseTransactionSummaryAppService : IApplicationService
{
    Task<SalesPersonWiseTransactionSummaryReportDto> GetReportAsync(GetSalesPersonWiseTransactionSummaryInput input);
}
