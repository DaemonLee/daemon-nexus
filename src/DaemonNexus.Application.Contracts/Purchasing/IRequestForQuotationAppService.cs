using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DaemonNexus.Shared;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface IRequestForQuotationAppService : IApplicationService
{
    Task<RfqDto> GetAsync(Guid id);
    Task<PagedResultDto<RfqDto>> GetListAsync(CompanyFilteredPagedRequestDto input);
    Task<RfqDto> CreateAsync(CreateRfqDto input);
    Task<RfqDto> SubmitAsync(Guid id);
    Task<RfqDto> CancelAsync(Guid id);
    Task<List<PendingMaterialRequestItemDto>> GetPendingMaterialRequestItemsAsync(Guid? companyId = null);
}

