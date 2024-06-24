using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System;

namespace CarShareAd.Web.Pages.BlockedUnlockModeTablets
{
    public class IndexModel : PageModel
    {
        [DataType(DataType.DateTime)]
        public DateTime BlockingStartDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime BlockingEndDate { get; set; }

        public void OnGet()
        {
        }
    }
}
