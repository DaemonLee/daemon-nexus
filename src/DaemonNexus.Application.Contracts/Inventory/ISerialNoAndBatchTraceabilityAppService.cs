using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface ISerialNoAndBatchTraceabilityAppService : IApplicationService
{
    Task<SerialNoAndBatchTraceabilityReportDto> GetReportAsync(SerialNoAndBatchTraceabilityFilterDto input);
}
