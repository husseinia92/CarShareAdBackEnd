using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarShareAd.AdvertisementCounts;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace CarShareAd.Controllers.AdvertisementCounts
{
    public class AdvertisementCountController : AbpControllerBase
    {
        protected readonly IAdvertisementCountMobileAppService _advertisementCountMobileAppService;

        public AdvertisementCountController(IAdvertisementCountMobileAppService advertisementCountMobileAppService)
        {
            _advertisementCountMobileAppService = advertisementCountMobileAppService;
        }

        public async Task<IActionResult> UpdateAdvertisementCount(List<UpdateAdvertisementCountDto> input)
        {
            await _advertisementCountMobileAppService.UpdateAdvertisementCount(input);
            return Ok();
        }
    }
}
