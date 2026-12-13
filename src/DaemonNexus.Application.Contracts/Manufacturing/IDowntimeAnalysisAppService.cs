using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IDowntimeAnalysisAppService : IApplicationService
{
    Task<DowntimeAnalysisReportDto> GetReportAsync(DowntimeAnalysisRequestDto input);
}
