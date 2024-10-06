using CarShareAd.Weather;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CarShareAd.Controllers.Weather
{
    [Route("api/app/weather-mobile")]
    public class WeatherMobileController : CarShareAdController
    {
        private readonly IWeatherAppService _weatherAppService;

        public WeatherMobileController(IWeatherAppService weatherAppService)
        {
            _weatherAppService = weatherAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(string location, Guid tabletId)
        {
            return Ok(await _weatherAppService.Current(location));
        }
    }
}
