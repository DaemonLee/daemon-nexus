using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IProductionPlanningReportAppService : IApplicationService
{
    Task<ProductionPlanningReportDto> GetReportAsync(ProductionPlanningReportFilterDto input);
}
