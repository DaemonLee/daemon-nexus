using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Purchasing;

public interface ISubcontractedRawMaterialsToBeTransferredAppService : IApplicationService
{
    Task<SubcontractedRawMaterialsToBeTransferredReportDto> GetReportAsync(SubcontractedRawMaterialsToBeTransferredFilterDto input);
}
