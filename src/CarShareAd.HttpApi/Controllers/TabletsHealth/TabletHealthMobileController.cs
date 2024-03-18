using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarShareAd.TabletsHealth;
using Microsoft.AspNetCore.Mvc;

namespace CarShareAd.Controllers.TabletsHealth
{
    public class TabletHealthMobileController : CarShareAdController
    {
        private readonly ITabletHealthAppService _tabletHealthAppService;
        public TabletHealthMobileController(ITabletHealthAppService tabletHealthAppService)
        {
            _tabletHealthAppService = tabletHealthAppService;
        }
        public async Task<IActionResult> Create(TabletsHealthCreateDto input)
        {
           await _tabletHealthAppService.Create(input);
            return Ok();
        }
    }
}
