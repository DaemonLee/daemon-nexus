using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IBomSearchAppService : IApplicationService
{
    Task<BomSearchReportDto> SearchAsync(BomSearchFilterDto input);
}
