using CarShareAd.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace CarShareAd.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class CarShareAdPageModel : AbpPageModel
{
    protected CarShareAdPageModel()
    {
        LocalizationResourceType = typeof(CarShareAdResource);
    }
}
