using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IPosRegisterAppService : IApplicationService
{
    Task<PosRegisterDto> GetReportAsync(PosRegisterRequestDto input);
}
