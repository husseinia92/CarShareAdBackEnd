using CarShareAd.Tablets;
using CarShareAd.TabletsLockMode;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarShareAd.Controllers.Tablets
{
    [Route("api/app/tablet-mobile")]
    public class TabletMobileController : CarShareAdController
    {
        private readonly ITabletMobileAppService _tabletMobileAppService;
        private readonly ITabletLockModeMobileAppService _tabletLockModeMobileAppService;

        public TabletMobileController(ITabletMobileAppService tabletMobileAppService,
            ITabletLockModeMobileAppService tabletLockModeMobileAppService)
        {
            _tabletMobileAppService = tabletMobileAppService;
            _tabletLockModeMobileAppService = tabletLockModeMobileAppService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTabletDto input)
        {
            return Ok(await _tabletMobileAppService.CreateAsync(input));
        }

        [HttpGet]
        [Route("installation-placement-values")]
        public async Task<IActionResult> GetInstallationPlacementValues()
        {
            return Ok(await _tabletMobileAppService.GetInstallationPlacementValues());
        }

        [HttpPost]
        [Route("notify-lock-mode")]
        public async Task<IActionResult> NotifyLockMode([FromBody] TabletsLockModeNotifyDto input)
        {
            return Ok(await _tabletLockModeMobileAppService.NotifyLockModeAsync(input));
        }

        [HttpPost]
        [Route("validate-unlock-mode")]
        public async Task<IActionResult> ValidateUnlockMode([FromBody] TabletsLockModeValidateDto input)
        {
            return Ok(await _tabletLockModeMobileAppService.ValidateUnlockModeAsync(input));
        }

        [HttpDelete] // for reset tablet notification
        [Route("Delete/{id}")]
        public Task Delete(Guid id)
        {
            return _tabletMobileAppService.DeleteAsync(id);
        }

        [HttpPost]
        [Route("UpdateRegistrationToken")]
        public async Task<IActionResult> UpdateRegistrationToken([FromBody] UpdateRegistrationTokenDto input)
        {
            return Ok(await _tabletMobileAppService.UpdateRegistrationToken(input));
        }
    }
}
