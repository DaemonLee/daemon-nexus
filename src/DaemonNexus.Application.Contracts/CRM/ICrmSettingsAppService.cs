using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.CRM;

public interface ICrmSettingsAppService : IApplicationService
{
    Task<CrmSettingsDto> GetAsync();
    Task<CrmSettingsDto> UpdateAsync(UpdateCrmSettingsDto input);
}
