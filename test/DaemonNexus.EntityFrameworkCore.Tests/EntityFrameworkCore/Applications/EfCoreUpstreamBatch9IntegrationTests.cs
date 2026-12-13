using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch9IntegrationTests : UpstreamBatch9IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
