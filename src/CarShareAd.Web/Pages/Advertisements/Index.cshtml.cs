using CarShareAd.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class IndexModel : CarShareAdPageModel
    {
        [BindProperty(SupportsGet = true)]
        public bool ShowDemoAdvertisementsOnly { get; set; }
        public int AdvertisementStatus { get; set; }
        public List<SelectListItem> AdvertisementStatuses { get; set; } = [];
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;

        public IndexModel(IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public async Task OnGetAsync()
        {
            AdvertisementStatuses.Add(new SelectListItem()
            {
                Text = _stringLocalizer.GetString("AdvertisementStatusSelectAll"),
                Value = "0",
                Selected = true
            });
            var values = Enum.GetValues(typeof(AdvertisementStatus)).Cast<AdvertisementStatus>()
                .Where(e => e != Enums.AdvertisementStatus.None);
            foreach (var value in values)
            {
                AdvertisementStatuses.Add(new SelectListItem()
                {
                    Text = _stringLocalizer.GetString($"Enum:AdvertisementStatus.{(int)value}"),
                    Value = Convert.ToString((int)value)
                });
            }
        }
    }
}
