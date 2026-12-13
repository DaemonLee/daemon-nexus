using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ITerritoryTargetVarianceAppService : IApplicationService
{
    Task<TerritoryTargetVarianceReportDto> GetReportAsync(GetTerritoryTargetVarianceInput input);
}
