using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface ISerialNoLedgerAppService : IApplicationService
{
    Task<SerialNoLedgerReportDto> GetReportAsync(SerialNoLedgerFilterDto input);
}
