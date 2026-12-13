using DaemonNexus.Support;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreSupportReportAppServiceTests
    : SupportReportAppServiceTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
