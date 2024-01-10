using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace CarShareAd;

[Dependency(ReplaceServices = true)]
public class CarShareAdBrandingProvider : DefaultBrandingProvider
{
    public override string AppName => "CarShareAd";
}
