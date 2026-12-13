using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IProcessLossReportAppService : IApplicationService
{
    Task<ProcessLossReportDto> GetReportAsync(ProcessLossReportRequestDto input);
}
