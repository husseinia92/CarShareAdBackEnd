using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.AdvertisementsLeads
{
    [AllowAnonymous]
    public class LeadModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync(string returnUrl = "")
        {
            if (User != null && User.Identity != null && User.Identity.IsAuthenticated)
            {
                return Redirect(returnUrl);
            }

            return Redirect("/Account/Login" + $"?ReturnUrl={returnUrl}");
        }
    }
}
