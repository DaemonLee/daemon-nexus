using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface IProcurementTrackerAppService : IApplicationService
{
    Task<ProcurementTrackerReportDto> GetReportAsync(ProcurementTrackerFilterDto input);
}
