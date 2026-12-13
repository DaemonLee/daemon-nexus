using DaemonNexus.Workflow;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreApprovalNotificationTests : ApprovalNotificationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
