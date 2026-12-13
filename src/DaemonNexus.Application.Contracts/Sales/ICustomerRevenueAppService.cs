using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ICustomerRevenueAppService : IApplicationService
{
    Task<CustomerRevenueReportDto> GetReportAsync(RegisterFilterDto input);
}
