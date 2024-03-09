using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Mvc;

namespace CarShareAd.Controllers.Vehicles
{
    public class VehicleMobileController : CarShareAdController
    {
        protected readonly IVehicleMobileAppService _vehicleMobileAppService;

        public VehicleMobileController(IVehicleMobileAppService vehicleMobileAppService)
        {
            _vehicleMobileAppService = vehicleMobileAppService;
        }
        public async Task<IActionResult> UpdateVehicleGeolocation(UpdateVehicleGeolocationDto input)
        {
            await _vehicleMobileAppService.UpdateVehicleGeolocation(input);
            return Ok();
        }
    }
}
