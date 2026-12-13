using System;
using System.Threading.Tasks;
using DaemonNexus.Dtos;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IQualityInspectionAppService : IApplicationService
{
    Task<PagedResultDto<QualityInspectionDto>> GetListAsync(GetQualityInspectionListDto input);
    Task<QualityInspectionDto> GetAsync(Guid id);
    Task<QualityInspectionDto> CreateAsync(CreateQualityInspectionDto input);
    Task<QualityInspectionDto> SubmitAsync(Guid id);
    Task<QualityInspectionDto> CancelAsync(Guid id);
}
