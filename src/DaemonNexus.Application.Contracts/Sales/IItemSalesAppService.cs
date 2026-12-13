using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IItemSalesAppService : IApplicationService
{
    Task<ItemSalesReportDto> GetReportAsync(RegisterFilterDto input);
    Task<ItemWiseSalesHistoryReportDto> GetHistoryReportAsync(GetItemWiseSalesHistoryDto input);
}
