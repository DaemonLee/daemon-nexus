using Volo.Abp.Modularity;

namespace DaemonNexus;

[DependsOn(
    typeof(DaemonNexusDomainModule),
    typeof(DaemonNexusTestBaseModule)
)]
public class DaemonNexusDomainTestModule : AbpModule
{

}
