using CarShareAd.Tablets;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarShareAd.Controllers.Tablets
{
    [Route("api/app/tablet-mobile")]
    public class TabletMobileController : CarShareAdController
    {
        private readonly ITabletMobileAppService _tabletMobileAppService;
        public TabletMobileController(ITabletMobileAppService tabletMobileAppService)
        {
            _tabletMobileAppService = tabletMobileAppService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTabletDto input)
        {
            return Ok(await _tabletMobileAppService.CreateAsync(input));
        }

        [HttpGet]
        [Route("Installation-Placement-Values")]
        public async Task<IActionResult> GetInstallationPlacementValues()
        {
            return Ok(await _tabletMobileAppService.GetInstallationPlacementValues());
        }
    }
}
