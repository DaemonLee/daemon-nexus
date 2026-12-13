using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Core;

public interface IBranchAppService :
    ICrudAppService<
        BranchDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateBranchDto>
{
}
