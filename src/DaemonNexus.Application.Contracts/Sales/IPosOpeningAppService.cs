using System;
using System.Threading.Tasks;
using DaemonNexus.Shared;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IPosOpeningAppService : IApplicationService
{
    Task<PosOpeningDto> GetAsync(Guid id);
    Task<PagedResultDto<PosOpeningDto>> GetListAsync(CompanyFilteredPagedRequestDto input);
    Task<PosOpeningDto> CreateAsync(CreatePosOpeningDto input);
    Task<PosOpeningDto?> GetCurrentOpenAsync(Guid userId);
    Task<PosOpeningDto> CancelAsync(Guid id);
}
