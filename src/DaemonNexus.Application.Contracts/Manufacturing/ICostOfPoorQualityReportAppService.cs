using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface ICostOfPoorQualityReportAppService : IApplicationService
{
    Task<CostOfPoorQualityReportDto> GetReportAsync(CostOfPoorQualityReportRequestDto input);
}
