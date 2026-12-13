using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Accounting;

public interface IGlRepostAppService : IApplicationService
{
    Task<GlRepostResultDto> RepostAsync(RepostGlDto input);
    Task<GlRepostResultDto> RepostBatchAsync(RepostBatchGlDto input);
}
