using System.Threading.Tasks;
using DaemonNexus.Sales;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface ISupplierDeliveryPerformanceAppService : IApplicationService
{
    Task<DeliveryPerformanceReportDto> GetReportAsync(RegisterFilterDto input);
}
