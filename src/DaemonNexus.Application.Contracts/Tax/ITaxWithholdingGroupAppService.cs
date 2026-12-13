using System;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Tax;

public interface ITaxWithholdingGroupAppService : ICrudAppService<TaxWithholdingGroupDto, Guid, GetTaxWithholdingGroupListDto, CreateUpdateTaxWithholdingGroupDto, CreateUpdateTaxWithholdingGroupDto>
{
}
