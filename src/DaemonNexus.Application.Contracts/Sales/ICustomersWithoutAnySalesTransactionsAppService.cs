using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface ICustomersWithoutAnySalesTransactionsAppService : IApplicationService
{
    Task<CustomersWithoutAnySalesTransactionsReportDto> GetReportAsync(CustomersWithoutAnySalesTransactionsFilterDto input);
}
