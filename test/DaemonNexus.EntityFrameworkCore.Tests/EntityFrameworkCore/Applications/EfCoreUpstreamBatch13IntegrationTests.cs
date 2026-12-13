using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch13IntegrationTests : UpstreamBatch13IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
