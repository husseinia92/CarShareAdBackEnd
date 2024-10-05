using CarShareAd.Advertisements;
using CarShareAd.AdvertisementsSettings;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CarShareAd.Controllers.AdvertisementsSettings
{
    [Route("api/app/advertisement-setting-mobile")]
    public class AdvertisementSettingMobileController(IAdvertisementSettingMobileAppService advertisementSettingMobileAppService,
        IAdvertisementMobileAppService advertisementMobileAppService) : CarShareAdController
    {
        private readonly IAdvertisementSettingMobileAppService _advertisementSettingMobileAppService = advertisementSettingMobileAppService;
        private readonly IAdvertisementMobileAppService _advertisementMobileAppService = advertisementMobileAppService;

        [HttpGet]
        public async Task<AdvertisementSettingMobileDto> Settings()
        {
            return await _advertisementSettingMobileAppService.GetAsync();
        }
        [HttpGet]
        [Route("download/{id}")]
        public async Task<DownloadResourceMobileDto> Download(Guid id)
        {
            return await _advertisementMobileAppService.Download(id, false);
        }
    }
}
