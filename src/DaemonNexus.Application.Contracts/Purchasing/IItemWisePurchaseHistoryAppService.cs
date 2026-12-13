using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface IItemWisePurchaseHistoryAppService : IApplicationService
{
    Task<ItemWisePurchaseHistoryReportDto> GetHistoryAsync(GetItemWisePurchaseHistoryDto input);
}
