using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch28IntegrationTests : UpstreamBatch28IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
