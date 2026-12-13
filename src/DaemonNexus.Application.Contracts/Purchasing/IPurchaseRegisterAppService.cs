using System.Threading.Tasks;
using DaemonNexus.Sales;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface IPurchaseRegisterAppService : IApplicationService
{
    Task<RegisterReportDto<PurchaseRegisterLineDto>> GetReportAsync(RegisterFilterDto input);
    Task<RegisterReportDto<ItemWisePurchaseRegisterLineDto>> GetItemWiseReportAsync(ItemWiseRegisterFilterDto input);
}
