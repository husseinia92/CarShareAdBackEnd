using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace CarShareAd.Repositories
{
    public class CarShareAdRepositoriesModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddScoped<ICarShareAdDapperRepository, CarShareAdDapperRepository>();
        }
    }
}
