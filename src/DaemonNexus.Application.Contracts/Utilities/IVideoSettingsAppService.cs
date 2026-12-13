using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Utilities;

public interface IVideoSettingsAppService : IApplicationService
{
    Task<VideoSettingsDto> GetAsync();
    Task<VideoSettingsDto> UpdateAsync(UpdateVideoSettingsDto input);
}
