using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface ILandedCostReportAppService : IApplicationService
{
    Task<LandedCostReportDto> GetReportAsync(LandedCostReportFilterDto input);
}
