using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ISalesPersonTargetVarianceAppService : IApplicationService
{
    Task<SalesPersonTargetVarianceReportDto> GetReportAsync(GetSalesPersonTargetVarianceInput input);
}
