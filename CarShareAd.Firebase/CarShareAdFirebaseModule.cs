using CarShareAd.Firebase.FlatDictionary;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace CarShareAd.Firebase
{
    public class CarShareAdFirebaseModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            //var configuration = context.Services.GetConfiguration();

           
            //FirebaseApp.Create(new AppOptions()
            //{
            //    Credential = GoogleCredential.FromFile(configuration["Firebase:KeyPath"]),//GoogleCredential.GetApplicationDefault(),
            //    ProjectId = configuration["Firebase:ProjectId"]//"test-65b0e",
            //});

            //context.Services.AddScoped<IFlatDictionaryProvider, FlatDictionaryProvider>();
        }
    }
}
