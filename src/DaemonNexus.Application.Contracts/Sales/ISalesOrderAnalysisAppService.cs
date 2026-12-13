using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ISalesOrderAnalysisAppService : IApplicationService
{
    Task<SalesOrderAnalysisReportDto> GetAnalysisAsync(GetSalesOrderAnalysisDto input);
}
