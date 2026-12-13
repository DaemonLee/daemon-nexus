using System;
using Volo.Abp.Application.Services;

namespace DaemonNexus.EDI;

public interface ICommonCodeAppService : ICrudAppService<CommonCodeDto, Guid, GetCommonCodeListDto, CreateUpdateCommonCodeDto, CreateUpdateCommonCodeDto>
{
}
