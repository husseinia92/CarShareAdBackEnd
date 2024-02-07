using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;

namespace CarShareAd.Web;

[Dependency(ReplaceServices = true)]
public class CarShareAdBrandingProvider : DefaultBrandingProvider
{
    public override string AppName => "CarShareAd";
}
