using DaemonNexus.Manufacturing;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreWorkOrderOverdueNotificationRecipientTests : WorkOrderOverdueNotificationRecipientTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
