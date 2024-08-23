using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using System.Globalization;

namespace CarShareAd.Web.Pages.NotFound
{
    public class IndexModel : PageModel
    {
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        public string TitleAR { get; set; }
        public string TitleEN { get; set; }
        public IndexModel(IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public void OnGet(string feature)
        {
            string msgID = string.Empty;

            switch (feature?.ToLower())
            {
                case "contactadvertiser":
                    msgID = "ContactAdvertiserFeatureDisabledMsg";
                    break;
                case "voucher":
                    msgID = "VoucherFeatureDisabledMsg";
                    break;
                case "externalresource":
                    msgID = "ExternalResourceURLFeatureDisabledMsg";
                    break;
                default:
                    msgID = "GeneralFeatureDisabledMsg";
                    break;
            }

            CultureInfo.CurrentCulture = new CultureInfo("ar");
            CultureInfo.CurrentUICulture = new CultureInfo("ar");
            TitleAR = _stringLocalizer.GetString(msgID);
            CultureInfo.CurrentCulture = new CultureInfo("en");
            CultureInfo.CurrentUICulture = new CultureInfo("en");
            TitleEN = _stringLocalizer.GetString(msgID);
        }
    }
}
