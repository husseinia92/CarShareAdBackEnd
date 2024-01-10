using Volo.Abp.Modularity;

namespace CarShareAd;

public abstract class CarShareAdApplicationTestBase<TStartupModule> : CarShareAdTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
