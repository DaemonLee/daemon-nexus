using System.Threading.Tasks;
using DaemonNexus.Sales;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface ISupplierPaymentSummaryAppService : IApplicationService
{
    Task<SupplierPaymentSummaryReportDto> GetReportAsync(RegisterFilterDto input);
}
