using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IItemwiseRecommendedReorderLevelAppService : IApplicationService
{
    Task<ItemwiseRecommendedReorderLevelReportDto> GetReportAsync(ItemwiseRecommendedReorderLevelFilterDto input);
}
