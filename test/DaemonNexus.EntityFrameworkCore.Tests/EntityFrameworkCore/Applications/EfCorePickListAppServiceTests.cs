using DaemonNexus.Inventory.Tests;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCorePickListAppServiceTests : PickListAppService_Tests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
