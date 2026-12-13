using DaemonNexus.CRM;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreCrmReportAppServiceTests
    : CrmReportAppServiceTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
