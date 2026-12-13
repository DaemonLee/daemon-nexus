using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Accounting;

public interface IInvalidLedgerEntriesAppService : IApplicationService
{
    Task<InvalidLedgerEntriesReportDto> GetReportAsync(InvalidLedgerEntriesRequestDto input);
}
