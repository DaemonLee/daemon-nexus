using DaemonNexus.Tax;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreTaxWithholdingReportAppServiceTests
    : TaxWithholdingReportAppServiceTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
