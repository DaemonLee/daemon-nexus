using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch12IntegrationTests : UpstreamBatch12IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
