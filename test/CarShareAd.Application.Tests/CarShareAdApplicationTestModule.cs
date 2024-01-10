using Volo.Abp.Modularity;

namespace CarShareAd;

[DependsOn(
    typeof(CarShareAdApplicationModule),
    typeof(CarShareAdDomainTestModule)
)]
public class CarShareAdApplicationTestModule : AbpModule
{

}
