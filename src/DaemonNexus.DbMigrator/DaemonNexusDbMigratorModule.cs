using DaemonNexus.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace DaemonNexus.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(DaemonNexusEntityFrameworkCoreModule),
    typeof(DaemonNexusApplicationContractsModule)
)]
public class DaemonNexusDbMigratorModule : AbpModule
{
}
