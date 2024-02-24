using CarShareAd.AdvertisementsSettings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShareAd.Web.Pages.AdvertisementsSettings
{
    public class IndexModel : CarShareAdPageModel
    {
        [BindProperty]
        public CreateUpdateAdvertisementSettingDto AdvertisementSetting { get; set; }
        public void OnGet()
        {
            AdvertisementSetting = new CreateUpdateAdvertisementSettingDto();
        }
    }
}
