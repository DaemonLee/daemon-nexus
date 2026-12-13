using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface INegativeBatchReportAppService : IApplicationService
{
    Task<NegativeBatchReportDto> GetReportAsync(NegativeBatchFilterDto input);
}
