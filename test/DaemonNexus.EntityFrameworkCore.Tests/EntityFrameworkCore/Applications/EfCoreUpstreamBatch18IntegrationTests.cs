using DaemonNexus.EntityFrameworkCore;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreUpstreamBatch18IntegrationTests : UpstreamBatch18IntegrationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
