using DaemonNexus.Samples;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Domains;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<DaemonNexusEntityFrameworkCoreTestModule>
{

}
