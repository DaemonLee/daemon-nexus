using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Accounting;

public interface IAccountsSettingsAppService : IApplicationService
{
    Task<AccountsSettingsDto> GetAsync();
    Task<AccountsSettingsDto> UpdateAsync(UpdateAccountsSettingsDto input);
}
