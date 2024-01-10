using Volo.Abp.Modularity;

namespace CarShareAd;

[DependsOn(
    typeof(CarShareAdDomainModule),
    typeof(CarShareAdTestBaseModule)
)]
public class CarShareAdDomainTestModule : AbpModule
{

}
