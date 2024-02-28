using CarShareAd.AdvertisementsSettings;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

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

        public async Task<IActionResult> OnPostAsync()
        {
            return NoContent();
        }
    }
}
