using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.Redirects
{
    [AllowAnonymous]
    public class RedirectModel : CarShareAdPageModel
    {
        public async Task<IActionResult> OnGetAsync(string ReturnUrl = "")
        {
            if (User != null && User.Identity != null && User.Identity.IsAuthenticated)
            {
                return Redirect(ReturnUrl);
            }

            return Redirect("/Account/Login" + $"?ReturnUrl={ReturnUrl}");
        }
    }
}
