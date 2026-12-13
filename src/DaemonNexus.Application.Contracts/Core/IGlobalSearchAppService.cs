using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Core;

public interface IGlobalSearchAppService : IApplicationService
{
    Task<List<SearchResultDto>> SearchAsync(GlobalSearchInput input);
}
