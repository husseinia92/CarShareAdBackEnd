using CarShareAd.Weather;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CarShareAd.Controllers.Weather
{
    [Route("api/app/weather")]
    public class WeatherAPIController : CarShareAdController
    {
        private readonly IWeatherAppService _weatherAppService;

        public WeatherAPIController(IWeatherAppService weatherAppService)
        {
            _weatherAppService = weatherAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(string location)
        {
            return Ok(await _weatherAppService.Current(location));
        }
    }
}
