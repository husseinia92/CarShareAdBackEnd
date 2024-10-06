using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using static CarShareAd.Weather.WeatherDto;

namespace CarShareAd.Weather
{
    public interface IWeatherAppService : IApplicationService
    {
        Task<ResultDto> Current(string location);
    }
}
