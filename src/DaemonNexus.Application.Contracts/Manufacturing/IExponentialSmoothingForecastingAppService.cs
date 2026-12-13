using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IExponentialSmoothingForecastingAppService : IApplicationService
{
    Task<ExponentialSmoothingForecastingDto> GetForecastAsync(ExponentialSmoothingForecastingFilterDto input);
}
