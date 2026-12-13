using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch10IntegrationTests : UpstreamBatch10IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
