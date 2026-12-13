using DaemonNexus.Inventory;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreStockReconciliationReservationGuardTests : StockReconciliationReservationGuardTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
