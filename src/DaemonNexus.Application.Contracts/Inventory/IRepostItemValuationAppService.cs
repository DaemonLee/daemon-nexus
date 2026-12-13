using System;
using System.Threading.Tasks;
using DaemonNexus.Shared;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IRepostItemValuationAppService : IApplicationService
{
    Task<PagedResultDto<RepostItemValuationDto>> GetListAsync(CompanyFilteredPagedRequestDto input);
    Task<RepostItemValuationDto> GetAsync(Guid id);
    Task<RepostItemValuationDto> CreateAsync(CreateRepostItemValuationDto input);
    Task<int> GetPendingCountAsync(Guid companyId);
    Task<RepostItemValuationDto> RestartAsync(Guid id);
    Task<RepostItemValuationDto> CancelAsync(Guid id);
    Task<RepostItemValuationSummaryDto> GetSummaryAsync(Guid companyId);
}
