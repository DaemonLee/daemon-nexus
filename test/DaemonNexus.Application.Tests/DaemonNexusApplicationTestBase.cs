using Volo.Abp.Modularity;

namespace DaemonNexus;

public abstract class DaemonNexusApplicationTestBase<TStartupModule> : DaemonNexusTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
