using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.Enums;
using CarShareAd.Web.Containers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.BlobStoring;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class CreateModalModel : CarShareAdPageModel
    {
        [BindProperty]
        public CreateAdvertisementDto Advertisement { get; set; }

        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IAdvertiserAppService _advertiserAppService;
        private readonly IBlobContainer<AdvertisementContainerConfiguration> _blobContainer;

        public List<SelectListItem> advertisersList { get; set; }

        public CreateModalModel(IAdvertisementAppService advertisementAppService, IAdvertiserAppService advertiserAppService, IBlobContainer<AdvertisementContainerConfiguration> blobContainer)
        {
            _advertisementAppService = advertisementAppService;
            _advertiserAppService = advertiserAppService;
            _blobContainer = blobContainer;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            Advertisement = new CreateAdvertisementDto();
            advertisersList = await GetAdvertisers();
            return Page();
        }

        private async Task<List<SelectListItem>> GetAdvertisers()
        {
            var advertisers = await _advertiserAppService.GetAllActiveAsync();

            var selectList = new List<SelectListItem>();

            foreach (var advertiser in advertisers)
            {
                selectList.Add(new SelectListItem(advertiser.Name, advertiser.Id.ToString()));
            }

            return selectList;
        }
        private async Task<List<SelectListItem>> GetAdvertisementTypes()
        {
            var selectList = new List<SelectListItem>
            {
                new SelectListItem(AdvertismentType.Image.ToString(), ((int)AdvertismentType.Image).ToString()),
                new SelectListItem(AdvertismentType.Video.ToString(), ((int)AdvertismentType.Video).ToString())
            };

            return selectList;
        }

        public async Task<IActionResult> OnPostAsync()
        {

            await _advertisementAppService.CreateAsync(Advertisement);
            return NoContent();

        }

    }
}
