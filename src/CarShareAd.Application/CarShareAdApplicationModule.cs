using CarShareAd.Advertisements;
using CarShareAd.EmailSending;
using CarShareAd.Firebase;
using CarShareAd.Repositories;
using CarShareAd.Utilities;
using CarShareAd.Weather;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Account;
using Volo.Abp.AutoMapper;
using Volo.Abp.BlobStoring;
using Volo.Abp.BlobStoring.FileSystem;
using Volo.Abp.Emailing;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;

namespace CarShareAd;

[DependsOn(
    typeof(CarShareAdDomainModule),
    typeof(AbpAccountApplicationModule),
    typeof(CarShareAdApplicationContractsModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule),
    typeof(AbpBlobStoringFileSystemModule),
    typeof(CarShareAdFirebaseModule),
    typeof(CarShareAdRepositoriesModule)
    )]
public class CarShareAdApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<CarShareAdApplicationModule>();
        });
        Configure<AbpBlobStoringOptions>(options =>
        {
            options.Containers.ConfigureDefault(container =>
            {
                container.IsMultiTenant = false;
                container.UseFileSystem(fileSystem =>
                {
                    fileSystem.BasePath = configuration["BlobStorage:BasePath"]!; ;
                });
            });
        });
        Configure<GoogleCaptchaConfig>(context.Services.GetConfiguration().GetSection("GoogleReCaptcha"));
        context.Services.AddScoped<IEmailSender, EmailSender>();
        context.Services.AddScoped<IGoogleCaptchaService, GoogleCaptchaService>();
        context.Services.AddScoped<IAdvertisementFileService, AdvertisementFileService>();
        context.Services.AddHttpClient<WeatherAppService>();
        //#if DEBUG
        //        context.Services.Replace(ServiceDescriptor.Singleton<IEmailSender, NullEmailSender>());
        //#endif
    }
}
