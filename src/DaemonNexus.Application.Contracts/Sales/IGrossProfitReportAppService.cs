using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IGrossProfitReportAppService : IApplicationService
{
    Task<GrossProfitReportDto> GetReportAsync(GrossProfitRequestDto input);
}
