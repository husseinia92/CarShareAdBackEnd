using CarShareAd.Tablets;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CarShareAd.Controllers.Tablets
{
    public class TabletMobileController : CarShareAdController
    {
        private readonly ITabletMobileAppService _tabletMobileAppService;
        public TabletMobileController(ITabletMobileAppService tabletMobileAppService)
        {
            _tabletMobileAppService = tabletMobileAppService;
        }

        public async Task<IActionResult> Create(CreateTabletDto input)
        {
            return Ok(await _tabletMobileAppService.CreateAsync(input));
        }
    }
}
