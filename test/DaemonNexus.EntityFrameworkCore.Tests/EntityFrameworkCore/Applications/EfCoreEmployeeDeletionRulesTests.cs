using DaemonNexus.HumanResources;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreEmployeeDeletionRulesTests : EmployeeDeletionRulesTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
