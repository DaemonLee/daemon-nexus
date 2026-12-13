using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IDeliveryNoteTrendsAppService : IApplicationService
{
    Task<DeliveryNoteTrendsReportDto> GetReportAsync(DeliveryNoteTrendsRequestDto input);
}
