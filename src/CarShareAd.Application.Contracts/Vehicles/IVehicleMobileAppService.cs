using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace CarShareAd.Vehicles
{
    public interface IVehicleMobileAppService : IApplicationService
    {
        Task UpdateVehicleGeolocation(UpdateVehicleGeolocationDto input);
    }
}
