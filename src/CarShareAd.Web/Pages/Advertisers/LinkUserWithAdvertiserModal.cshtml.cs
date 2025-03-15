using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.Tablets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static CarShareAd.Web.Pages.Tablets.EditModalModel;

namespace CarShareAd.Web.Pages.Advertisers
{
    public class LinkUserWithAdvertiserModalModel : CarShareAdPageModel
    {
        private readonly IAdvertiserAppService _advertiserAppService;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        public AdvertiserDto Advertiser { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertiserId { get; set; }
        public List<SelectListItem> UserDropdownItems { get; set; } = [];
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid? UserId { get; set; }

        public LinkUserWithAdvertiserModalModel(IAdvertiserAppService advertiserAppService,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _advertiserAppService = advertiserAppService;
            _stringLocalizer = stringLocalizer;
        }

        public async Task OnGetAsync(Guid id)
        {
            Advertiser = await _advertiserAppService.GetAsync(id);
            AdvertiserId = Advertiser.Id;
            var users = await _advertiserAppService.GetUsersAsync();

            var userDropdownItems = users.Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = $"{user.Name}-{user.Email}-{user.PhoneNumber}"
            }).ToList();

            userDropdownItems.Insert(0, new SelectListItem
            {
                Value = Guid.Empty.ToString(),
                Selected = true,
                Disabled = true,
                Text = _stringLocalizer.GetString("SelectUser")
            });

            UserDropdownItems = userDropdownItems;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _advertiserAppService.LinkUserWithAdvertiser(UserId.GetValueOrDefault(), AdvertiserId);
            return NoContent();
        }
    }
}
