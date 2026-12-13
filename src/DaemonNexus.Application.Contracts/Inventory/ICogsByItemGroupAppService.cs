using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface ICogsByItemGroupAppService : IApplicationService
{
    Task<CogsByItemGroupReportDto> GetReportAsync(CogsByItemGroupFilterDto input);
}
