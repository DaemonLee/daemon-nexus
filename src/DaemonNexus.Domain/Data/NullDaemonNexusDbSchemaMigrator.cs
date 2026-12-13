using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace DaemonNexus.Data;

/* This is used if database provider does't define
 * IDaemonNexusDbSchemaMigrator implementation.
 */
public class NullDaemonNexusDbSchemaMigrator : IDaemonNexusDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
