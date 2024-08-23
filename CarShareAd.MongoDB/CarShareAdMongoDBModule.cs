using CarShareAd.MongoDB.Contracts;
using CarShareAd.MongoDB.Models;
using CarShareAd.MongoDB.Repositories;
using CarShareAd.MongoDB.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Volo.Abp.AutoMapper;
using Volo.Abp.Modularity;

namespace CarShareAd.MongoDB
{
    public class CarShareAdMongoDBModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();
            context.Services.Configure<MongoDbSettings>(configuration.GetSection("MongoDB"));

            context.Services.AddSingleton<IMongoClient, MongoClient>(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
                return new MongoClient(settings.ConnectionString);
            });

            context.Services.AddScoped(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
                var client = sp.GetRequiredService<IMongoClient>();
                return client.GetDatabase(settings.DatabaseName);
            });

            Configure<AbpAutoMapperOptions>(options =>
            {
                options.AddMaps<CarShareAdMongoDBModule>();
            });

            context.Services.AddScoped<IVehicleLocationRepository, VehicleLocationRepository>();
            context.Services.AddScoped<IVehicleGeolocationAppService, VehicleGeolocationAppService>();
        }
    }
}
