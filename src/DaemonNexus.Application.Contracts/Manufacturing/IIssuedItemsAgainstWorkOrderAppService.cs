using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Manufacturing;

public interface IIssuedItemsAgainstWorkOrderAppService : IApplicationService
{
    Task<IssuedItemsAgainstWorkOrderReportDto> GetReportAsync(IssuedItemsAgainstWorkOrderRequestDto input);
}
