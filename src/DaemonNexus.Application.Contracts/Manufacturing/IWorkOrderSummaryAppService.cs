using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IWorkOrderSummaryAppService : IApplicationService
{
    Task<WorkOrderSummaryDto> GetSummaryAsync(WorkOrderSummaryRequestDto input);
}
