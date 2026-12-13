using Xunit;

namespace DaemonNexus.EntityFrameworkCore;

[CollectionDefinition(DaemonNexusTestConsts.CollectionDefinitionName)]
public class DaemonNexusEntityFrameworkCoreCollection : ICollectionFixture<DaemonNexusEntityFrameworkCoreFixture>
{

}
