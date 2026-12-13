using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ICustomerWiseItemPriceAppService : IApplicationService
{
    Task<CustomerWiseItemPriceReportDto> GetReportAsync(GetCustomerWiseItemPriceInput input);
}
