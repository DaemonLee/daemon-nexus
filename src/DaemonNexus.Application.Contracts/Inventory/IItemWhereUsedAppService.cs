using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IItemWhereUsedAppService : IApplicationService
{
    Task<ItemWhereUsedReportDto> GetReportAsync(ItemWhereUsedRequestDto input);
}
