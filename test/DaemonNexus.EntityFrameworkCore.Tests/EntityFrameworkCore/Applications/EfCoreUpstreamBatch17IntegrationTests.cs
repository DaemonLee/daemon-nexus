using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch17IntegrationTests : UpstreamBatch17IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
