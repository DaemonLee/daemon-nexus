using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch24IntegrationTests : UpstreamBatch24IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
