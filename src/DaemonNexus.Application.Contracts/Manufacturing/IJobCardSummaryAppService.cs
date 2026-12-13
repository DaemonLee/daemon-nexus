using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IJobCardSummaryAppService : IApplicationService
{
    Task<JobCardSummaryDto> GetSummaryAsync(JobCardSummaryRequestDto input);
}
