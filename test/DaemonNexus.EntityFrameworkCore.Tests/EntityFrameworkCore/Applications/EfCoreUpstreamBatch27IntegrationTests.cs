using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch27IntegrationTests : UpstreamBatch27IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
