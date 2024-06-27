using CarShareAd.MongoDB.Contracts;
using CarShareAd.VehicleGeolocations;
using Volo.Abp.DependencyInjection;

namespace CarShareAd.MongoDB.Services
{
    public class VehicleGeolocationAppService(IVehicleLocationRepository vehicleLocationRepository) : IVehicleGeolocationAppService, ISingletonDependency
    {
        private readonly IVehicleLocationRepository _vehicleLocationRepository = vehicleLocationRepository;

        public async Task CreateAsync(VehicleGeolocationDto input)
        {
            await _vehicleLocationRepository.CreateAsync(input);
        }

        public async Task<VehicleGeolocationDto> GetAsync(string id)
        {
            return await _vehicleLocationRepository.GetAsync(id);
        }

        public async Task<List<VehicleGeolocationDto>> ListAsync(VehicleListGeolocationDto vehicleListGeolocationDto)
        {
            return await _vehicleLocationRepository.ListAsync(vehicleListGeolocationDto);
        }
    }
}
