using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IItemDetailsAppService : IApplicationService
{
    Task<ItemDetailsDto> GetItemDetailsAsync(GetItemDetailsInput input);
}
