using CarShareAd.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace CarShareAd.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(CarShareAdEntityFrameworkCoreModule),
    typeof(CarShareAdApplicationContractsModule)
    )]
public class CarShareAdDbMigratorModule : AbpModule
{
}
