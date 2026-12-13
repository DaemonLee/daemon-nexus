using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DaemonNexus.Data;
using Volo.Abp.DependencyInjection;

namespace DaemonNexus.EntityFrameworkCore;

public class EntityFrameworkCoreDaemonNexusDbSchemaMigrator
    : IDaemonNexusDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreDaemonNexusDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the DaemonNexusDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<DaemonNexusDbContext>()
            .Database
            .MigrateAsync();
    }
}
