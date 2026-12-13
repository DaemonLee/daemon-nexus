using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Accounting;

public interface IBudgetVarianceReportAppService : IApplicationService
{
    Task<BudgetVarianceReportDto> GetReportAsync(BudgetVarianceRequestDto input);
}
