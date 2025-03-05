using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class CreateModalModel : CarShareAdPageModel
    {
        [BindProperty]
        public CreateAdvertisementDto Advertisement { get; set; }
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IAdvertiserAppService _advertiserAppService;
        private readonly IAdvertisementFileService _advertisementFileService;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;

        public List<SelectListItem> AdvertisersList { get; set; }

        public CreateModalModel(IAdvertisementAppService advertisementAppService,
            IAdvertiserAppService advertiserAppService,
            IAdvertisementFileService advertisementFileService,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _advertisementAppService = advertisementAppService;
            _advertiserAppService = advertiserAppService;
            _advertisementFileService = advertisementFileService;
            _stringLocalizer = stringLocalizer;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Advertisement = new CreateAdvertisementDto();
            AdvertisersList = await GetAdvertisers();
            return Page();
        }

        private async Task<List<SelectListItem>> GetAdvertisers()
        {
            var advertisers = await _advertiserAppService.GetAllActiveAsync();

            return advertisers
                .Select(advertiser => new SelectListItem($"{advertiser.Name}-{advertiser.LineOfBusiness}", advertiser.Id.ToString()))
                .ToList()
                .Prepend(new SelectListItem
                {
                    Value = Guid.Empty.ToString(),
                    Selected = true,
                    Disabled = true,
                    Text = _stringLocalizer.GetString("ChooseAdvertiser")
                })
                .ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Advertisement.FileName = Advertisement.AdvertisementFile.FileName;
            await _advertisementAppService.CreateAsync(Advertisement);
            return NoContent();
        }
    }
}
