using DaemonNexus.Purchasing;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreMaterialRequestScheduleDateGuardTests : MaterialRequestScheduleDateGuardTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
