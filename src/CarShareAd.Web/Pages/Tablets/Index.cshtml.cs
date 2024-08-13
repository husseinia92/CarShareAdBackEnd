using Microsoft.AspNetCore.Mvc;

namespace CarShareAd.Web.Pages.Tablets
{
    public class IndexModel : CarShareAdPageModel
    {
        [BindProperty(SupportsGet = true)]
        public bool ShowDemoTabletsOnly { get; set; }
        public void OnGet()
        {
        }
    }
}
