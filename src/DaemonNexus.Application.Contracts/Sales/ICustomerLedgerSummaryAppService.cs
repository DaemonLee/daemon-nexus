using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ICustomerLedgerSummaryAppService : IApplicationService
{
    Task<CustomerLedgerSummaryReportDto> GetReportAsync(CustomerLedgerSummaryRequestDto input);
}
