using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IItemPriceStockAppService : IApplicationService
{
    Task<ItemPriceStockReportDto> GetReportAsync(ItemPriceStockFilterDto input);
}
