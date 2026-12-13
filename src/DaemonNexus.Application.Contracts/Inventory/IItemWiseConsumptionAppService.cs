using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IItemWiseConsumptionAppService : IApplicationService
{
    Task<ItemWiseConsumptionReportDto> GetReportAsync(ItemWiseConsumptionRequestDto input);
}
