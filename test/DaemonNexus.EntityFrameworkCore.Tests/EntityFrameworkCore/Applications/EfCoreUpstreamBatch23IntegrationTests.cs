using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch23IntegrationTests : UpstreamBatch23IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
