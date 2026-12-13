using DaemonNexus.Core;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreRecurringOrderInvoiceJobTests : RecurringOrderInvoiceJobTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
