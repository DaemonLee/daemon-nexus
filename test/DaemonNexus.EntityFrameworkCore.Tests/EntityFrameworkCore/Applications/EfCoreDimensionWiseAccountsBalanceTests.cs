using DaemonNexus.Accounting;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreDimensionWiseAccountsBalanceTests
    : DimensionWiseAccountsBalanceTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
