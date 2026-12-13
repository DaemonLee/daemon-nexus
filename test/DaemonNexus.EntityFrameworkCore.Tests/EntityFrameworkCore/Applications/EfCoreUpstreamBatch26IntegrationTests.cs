using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch26IntegrationTests : UpstreamBatch26IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
