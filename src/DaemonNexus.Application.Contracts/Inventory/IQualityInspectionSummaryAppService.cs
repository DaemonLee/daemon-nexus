using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Inventory;

public interface IQualityInspectionSummaryAppService : IApplicationService
{
    Task<QualityInspectionSummaryReportDto> GetReportAsync(QualityInspectionSummaryRequestDto input);
}
