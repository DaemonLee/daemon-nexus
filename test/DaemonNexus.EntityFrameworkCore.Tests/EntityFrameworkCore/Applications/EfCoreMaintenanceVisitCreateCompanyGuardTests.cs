using DaemonNexus.Assets;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreMaintenanceVisitCreateCompanyGuardTests : MaintenanceVisitCreateCompanyGuardTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
