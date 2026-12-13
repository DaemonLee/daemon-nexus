using System;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IPartySpecificItemAppService :
    ICrudAppService<
        PartySpecificItemDto,
        Guid,
        GetPartySpecificItemListDto,
        CreateUpdatePartySpecificItemDto>
{
}
