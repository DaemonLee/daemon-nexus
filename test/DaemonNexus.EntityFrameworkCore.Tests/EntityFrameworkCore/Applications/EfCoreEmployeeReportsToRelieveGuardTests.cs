using DaemonNexus.HumanResources;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreEmployeeReportsToRelieveGuardTests : EmployeeReportsToRelieveGuardTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
