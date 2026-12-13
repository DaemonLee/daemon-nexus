using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Accounting;

public interface ICashFlowForecastAppService : IApplicationService
{
    Task<CashFlowForecastDto> GetForecastAsync(CashFlowForecastRequestDto input);
}
