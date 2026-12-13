using System;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Telephony;

public interface ITelephonyCallTypeAppService : ICrudAppService<TelephonyCallTypeDto, Guid, GetTelephonyCallTypeListDto, CreateUpdateTelephonyCallTypeDto, CreateUpdateTelephonyCallTypeDto>
{
}
