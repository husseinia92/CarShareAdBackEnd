using Microsoft.AspNetCore.Mvc;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class IndexModel : CarShareAdPageModel
    {
        [BindProperty(SupportsGet = true)]
        public bool ShowDemoAdvertisementsOnly { get; set; }
        
        public void OnGet()
        {
		
        }
    }
}
