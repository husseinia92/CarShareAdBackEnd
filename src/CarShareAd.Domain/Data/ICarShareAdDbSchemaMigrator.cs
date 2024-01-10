using System.Threading.Tasks;

namespace CarShareAd.Data;

public interface ICarShareAdDbSchemaMigrator
{
    Task MigrateAsync();
}
