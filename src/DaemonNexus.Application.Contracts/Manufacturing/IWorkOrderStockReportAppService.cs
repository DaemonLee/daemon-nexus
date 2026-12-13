using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IWorkOrderStockReportAppService : IApplicationService
{
    Task<WorkOrderStockReportDto> GetReportAsync(WorkOrderStockReportRequestDto input);
}
