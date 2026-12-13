using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch11IntegrationTests : UpstreamBatch11IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
