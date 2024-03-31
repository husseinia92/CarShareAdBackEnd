using CarShareAd.AdvertisementsLeads;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CarShareAd.Web.Pages.AdvertisementsLeads
{
    public class InfoModel : CarShareAdPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertisementId { get; set; }
        public string LogoUrl { get; set; }
        public void OnGet()
        {
            LogoUrl = "/images/logo/leptonx/logo-dark.png";
            AdvertisementId = Guid.Parse("E762CA5F-ADDE-9AE8-54AC-3A117F22E56C");
        }
    }
}
