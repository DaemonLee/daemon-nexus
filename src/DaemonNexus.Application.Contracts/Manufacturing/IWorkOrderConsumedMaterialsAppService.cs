using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IWorkOrderConsumedMaterialsAppService : IApplicationService
{
    Task<WorkOrderConsumedMaterialsReportDto> GetReportAsync(WorkOrderConsumedMaterialsRequestDto input);
}
