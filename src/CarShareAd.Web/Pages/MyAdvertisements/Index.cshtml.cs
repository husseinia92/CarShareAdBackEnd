using CarShareAd.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Identity;

namespace CarShareAd.Web.Pages.MyAdvertisements
{
    public class IndexModel : CarShareAdPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertiserId { get; set; }
        public int AdvertisementStatus { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }
        public List<SelectListItem> AdvertisementStatuses { get; set; } = [];
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IdentityUserManager _identityUserManager;

        public IndexModel(IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IdentityUserManager identityUserManager)
        {
            _stringLocalizer = stringLocalizer;
            _identityUserManager = identityUserManager;
        }

        public async Task OnGetAsync()
        {
            var user = await _identityUserManager.GetUserAsync(User);
            if (user != null)
            {
                if (user.ExtraProperties.TryGetValue("AdvertiserId", out var advertiserIdObj)
                         && advertiserIdObj is Guid advertiserId)
                {
                    AdvertiserId = advertiserId;
                }
            }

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
