using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IPriceListAppService :
    ICrudAppService<PriceListDto, Guid, PagedAndSortedResultRequestDto, CreateUpdatePriceListDto>
{
}
