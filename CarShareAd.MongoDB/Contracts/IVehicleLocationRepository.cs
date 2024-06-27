using CarShareAd.VehicleGeolocations;
using Volo.Abp.DependencyInjection;

namespace CarShareAd.MongoDB.Contracts
{
    public interface IVehicleLocationRepository : ISingletonDependency
    {
        Task<VehicleGeolocationDto> GetAsync(string id);
        Task CreateAsync(VehicleGeolocationDto location);
        Task<List<VehicleGeolocationDto>> ListAsync(VehicleListGeolocationDto vehicleListGeolocationDto);
    }
}
