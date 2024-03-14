using CarShareAd.AdvertisementsSettings;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CarShareAd.Controllers.AdvertisementsSettings
{
    public class AdvertisementSettingMobileController(IAdvertisementSettingMobileAppService advertisementSettingMobileAppService) : CarShareAdController
    {
        protected readonly IAdvertisementSettingMobileAppService _advertisementSettingMobileAppService = advertisementSettingMobileAppService;

        [HttpGet]
        public async Task<AdvertisementSettingMobileDto> Settings()
        {
            return await _advertisementSettingMobileAppService.GetAsync();
        }
    }
}
