using System.Threading.Tasks;
using CarShareAd.TabletsHealth;
using Microsoft.AspNetCore.Mvc;

namespace CarShareAd.Controllers.TabletsHealth
{
    [Route("api/app/tablet-health-mobile")]
    public class TabletHealthMobileController : CarShareAdController
    {
        private readonly ITabletHealthMobileAppService _tabletHealthMobileAppService;
        public TabletHealthMobileController(ITabletHealthMobileAppService tabletHealthMobileAppService)
        {
            _tabletHealthMobileAppService = tabletHealthMobileAppService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TabletsHealthCreateDto input)
        {
            await _tabletHealthMobileAppService.CreateAsync(input);
            return Ok();
        }
    }
}
