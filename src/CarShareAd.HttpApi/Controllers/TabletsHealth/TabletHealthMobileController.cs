using System.Threading.Tasks;
using CarShareAd.TabletsHealth;
using Microsoft.AspNetCore.Mvc;

namespace CarShareAd.Controllers.TabletsHealth
{
    public class TabletHealthMobileController : CarShareAdController
    {
        private readonly ITabletHealthMobileAppService _tabletHealthMobileAppService;
        public TabletHealthMobileController(ITabletHealthMobileAppService tabletHealthMobileAppService)
        {
            _tabletHealthMobileAppService = tabletHealthMobileAppService;
        }

        public async Task<IActionResult> Create(TabletsHealthCreateDto input)
        {
            await _tabletHealthMobileAppService.CreateAsync(input);
            return Ok();
        }
    }
}
