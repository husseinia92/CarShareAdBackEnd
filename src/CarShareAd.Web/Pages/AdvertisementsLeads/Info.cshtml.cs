using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace CarShareAd.Web.Pages.AdvertisementsLeads
{
    public class InfoModel : CarShareAdPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertisementId { get; set; }
        [BindProperty]
        public CreateUpdateVehicleDto Vehicle { get; set; }
        public void OnGet()
        {
        }
    }
}
