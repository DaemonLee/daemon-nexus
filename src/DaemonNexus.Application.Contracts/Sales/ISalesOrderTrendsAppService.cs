using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ISalesOrderTrendsAppService : IApplicationService
{
    Task<SalesOrderTrendsReportDto> GetReportAsync(SalesOrderTrendsRequestDto input);
}
