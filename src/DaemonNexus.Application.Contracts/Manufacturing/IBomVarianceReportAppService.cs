using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IBomVarianceReportAppService : IApplicationService
{
    Task<BomVarianceReportDto> GetReportAsync(BomVarianceReportRequestDto input);
}
