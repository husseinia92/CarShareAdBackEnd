using Volo.Abp.Modularity;

namespace CarShareAd;

/* Inherit from this class for your domain layer tests. */
public abstract class CarShareAdDomainTestBase<TStartupModule> : CarShareAdTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
