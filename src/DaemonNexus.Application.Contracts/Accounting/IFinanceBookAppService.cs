using System;
using System.Threading.Tasks;
using DaemonNexus.Shared;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Accounting;

public interface IFinanceBookAppService : IApplicationService
{
    Task<FinanceBookDto> GetAsync(Guid id);
    Task<PagedResultDto<FinanceBookDto>> GetListAsync(CompanyFilteredPagedRequestDto input);
    Task<FinanceBookDto> CreateAsync(CreateFinanceBookDto input);
    Task<FinanceBookDto> SetDefaultAsync(Guid id);
    Task DeleteAsync(Guid id);
}
