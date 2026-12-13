using DaemonNexus.HumanResources;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreLeaveApproverEnforcementTests : LeaveApproverEnforcementTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
