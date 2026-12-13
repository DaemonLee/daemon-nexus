using DaemonNexus.Sales;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreDocumentConversionTests : DocumentConversionAppService_Tests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
