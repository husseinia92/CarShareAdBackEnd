using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CarShareAd.Data;
using Volo.Abp.DependencyInjection;

namespace CarShareAd.EntityFrameworkCore;

public class EntityFrameworkCoreCarShareAdDbSchemaMigrator
    : ICarShareAdDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreCarShareAdDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the CarShareAdDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<CarShareAdDbContext>()
            .Database
            .MigrateAsync();
    }
}
