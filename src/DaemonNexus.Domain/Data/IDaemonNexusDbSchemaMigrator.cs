using System.Threading.Tasks;

namespace DaemonNexus.Data;

public interface IDaemonNexusDbSchemaMigrator
{
    Task MigrateAsync();
}
