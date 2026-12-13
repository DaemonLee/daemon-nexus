using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch19IntegrationTests : UpstreamBatch19IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
