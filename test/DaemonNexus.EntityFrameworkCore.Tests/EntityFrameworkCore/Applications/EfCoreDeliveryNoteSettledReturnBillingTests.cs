using DaemonNexus.Sales;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreDeliveryNoteSettledReturnBillingTests : DeliveryNoteSettledReturnBillingTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
