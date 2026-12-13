using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch25IntegrationTests : UpstreamBatch25IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
