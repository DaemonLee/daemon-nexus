using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Core;

public interface IPartyDetailsAppService : IApplicationService
{
    Task<PartyDetailsDto> GetCustomerDetailsAsync(GetPartyDetailsInput input);
    Task<PartyDetailsDto> GetSupplierDetailsAsync(GetPartyDetailsInput input);
    Task<PartyDetailsDto> GetProspectDetailsAsync(GetPartyDetailsInput input);
}
