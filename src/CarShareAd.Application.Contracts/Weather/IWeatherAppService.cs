using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace CarShareAd.Weather
{
    public interface IWeatherAppService : IApplicationService
    {
        Task<string> Current(string location);
    }
}
