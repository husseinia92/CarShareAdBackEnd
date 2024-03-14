using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.AdvertisementsSettings
{
    public interface IAdvertisementSettingMobileAppService
    {
        Task<AdvertisementSettingMobileDto> GetAsync();
    }
}
