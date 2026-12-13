using DaemonNexus.Maintenance;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreMaintenanceScheduleGenerateScheduleTests : MaintenanceScheduleGenerateScheduleTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
