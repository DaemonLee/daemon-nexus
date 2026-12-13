using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.CRM;

public interface IAddressAndContactsAppService : IApplicationService
{
    Task<AddressAndContactsReportDto> GetReportAsync(GetAddressAndContactsInput input);
}
