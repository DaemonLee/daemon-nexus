using System;
using System.Threading.Tasks;
using DaemonNexus.Accounting;
using DaemonNexus.Accounting.Entities;
using DaemonNexus.Core.Entities;
using DaemonNexus.Sales.Entities;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Modularity;
using Xunit;

namespace DaemonNexus.Sales;

public abstract class CustomerPartyAccountGuardTests<TStartupModule> : DaemonNexusApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    [Fact]
    public async Task CreateAsync_PayableAccountFromOtherCompany_Throws()
    {
        await WithUnitOfWorkAsync(async () =>
        {
            var companyRepo = GetRequiredService<IRepository<Company, Guid>>();
            var accountRepo = GetRequiredService<IRepository<Account, Guid>>();
            var owner = await companyRepo.InsertAsync(new Company(Guid.NewGuid(), "Cust Acct Owner Co 1"), autoSave: true);
            var other = await companyRepo.InsertAsync(new Company(Guid.NewGuid(), "Cust Acct Other Co 1"), autoSave: true);
            var foreign = await accountRepo.InsertAsync(
                new Account(Guid.NewGuid(), other.Id, "2100-X1", "Foreign Receivable", AccountType.Asset), autoSave: true);

            await Should.ThrowAsync<BusinessException>(() =>
                GetRequiredService<ICustomerAppService>().CreateAsync(new CreateUpdateCustomerDto
                {
                    CompanyId = owner.Id,
                    Name = "Cust Acct Customer 1",
                    IsActive = true,
                    DefaultReceivableAccountId = foreign.Id,
                }));
        });
    }
}
