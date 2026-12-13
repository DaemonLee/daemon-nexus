using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch21IntegrationTests : UpstreamBatch21IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
