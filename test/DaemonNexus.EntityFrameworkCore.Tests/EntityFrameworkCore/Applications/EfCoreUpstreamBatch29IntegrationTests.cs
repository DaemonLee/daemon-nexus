using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch29IntegrationTests : UpstreamBatch29IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
