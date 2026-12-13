using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IItemShortageReportAppService : IApplicationService
{
    Task<ItemShortageReportDto> GetReportAsync(ItemShortageReportRequestDto input);
}
