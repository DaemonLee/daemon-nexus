using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Accounting;

public interface IUpcomingPaymentsDueAppService : IApplicationService
{
    Task<UpcomingPaymentsDueReportDto> GetReportAsync(GetUpcomingPaymentsDueInput input);
}
