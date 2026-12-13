using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IInactiveSalesItemsAppService : IApplicationService
{
    Task<InactiveSalesItemsReportDto> GetReportAsync(InactiveSalesItemsFilterDto input);
}
