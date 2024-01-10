using CarShareAd.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace CarShareAd.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class CarShareAdController : AbpControllerBase
{
    protected CarShareAdController()
    {
        LocalizationResource = typeof(CarShareAdResource);
    }
}
