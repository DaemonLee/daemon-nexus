using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch20IntegrationTests : UpstreamBatch20IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
