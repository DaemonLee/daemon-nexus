using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IInactiveCustomersAppService : IApplicationService
{
    Task<InactiveCustomersReportDto> GetReportAsync(InactiveCustomersFilterDto input);
}
