using System;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Accounting;

public interface IBankAppService : ICrudAppService<BankDto, Guid, GetBankListDto, CreateUpdateBankDto, CreateUpdateBankDto>
{
}
