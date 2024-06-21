using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Mvc;

namespace CarShareAd.Controllers.Vehicles
{
    [Route("api/app/vehicle-mobile")]
    public class VehicleMobileController : CarShareAdController
    {
        protected readonly IVehicleMobileAppService _vehicleMobileAppService;

        public VehicleMobileController(IVehicleMobileAppService vehicleMobileAppService)
        {
            _vehicleMobileAppService = vehicleMobileAppService;
        }

        [HttpPost]
        public async Task<IActionResult> UpdateVehicleGeolocation([FromBody] UpdateVehicleGeolocationDto input)
        {
            await _vehicleMobileAppService.UpdateVehicleGeolocation(input);
            return Ok();
        }
    }
}
