using CarShareAd.Tablets;
using CarShareAd.VehicleGeolocations;

namespace CarShareAd.MongoDB.Contracts
{
    public interface IVehicleGeolocationAppService 
    {
        Task CreateAsync(VehicleGeolocationDto input);
        Task<VehicleGeolocationDto> GetAsync(string id);
        Task<List<VehicleGeolocationDto>> ListAsync(VehicleListGeolocationDto vehicleListGeolocationDto);
        Task<List<DailyUsageReport>> GetAnalyzeUsage(TabletUsageInputDto input);
    }
}
