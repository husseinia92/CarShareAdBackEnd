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
    [Route("api/app/advertisement-count-mobile")]
    public class AdvertisementCountMobileController : CarShareAdController
    {
        protected readonly IAdvertisementCountMobileAppService _advertisementCountMobileAppService;

        public AdvertisementCountMobileController(IAdvertisementCountMobileAppService advertisementCountMobileAppService)
        {
            _advertisementCountMobileAppService = advertisementCountMobileAppService;
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAdvertisementCount(List<UpdateAdvertisementCountDto> input)
        {
            await _advertisementCountMobileAppService.UpdateAdvertisementCount(input);
            return Ok();
        }
    }
}
