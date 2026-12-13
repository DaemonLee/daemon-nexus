using System;
using Volo.Abp.Application.Services;

namespace DaemonNexus.CRM;

public interface IOpportunityTypeAppService : ICrudAppService<OpportunityTypeDto, Guid, GetOpportunityTypeListDto, CreateUpdateOpportunityTypeDto, CreateUpdateOpportunityTypeDto>
{
}
