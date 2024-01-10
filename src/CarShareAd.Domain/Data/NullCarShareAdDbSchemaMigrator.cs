using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace CarShareAd.Data;

/* This is used if database provider does't define
 * ICarShareAdDbSchemaMigrator implementation.
 */
public class NullCarShareAdDbSchemaMigrator : ICarShareAdDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
