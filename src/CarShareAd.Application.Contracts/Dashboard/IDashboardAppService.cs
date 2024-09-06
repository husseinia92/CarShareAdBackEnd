using CarShareAd.Advertisements;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Dashboard
{
    public interface IDashboardAppService
    {
        Task<DashboardStatisticsDto?> GetAdvertisementStatisticsAsync(Guid? advertisementId, DateTime? startDate, DateTime? endDate);
        Task<List<DailyStatisticsDto>> GetDailyStatisticsAsync(Guid? advertisementId, DateTime? startDate, DateTime? endDate);
        Task<List<LocationDto>> GetVehiclesGeoLocationAsync(Guid? advertisementId, DateTime? startDate, DateTime? endDate);
        Task<List<AdvertisementDto>> GetAdvertisements(Guid? advertiserId);
        Task<AdvertisementDto> GetAdvertisement(Guid id);
        Task<List<LocationDto>> GetVehiclesGeoLocationLiveAsync(Guid? advertisementId, DateTime? startDate, DateTime? endDate);
    }
}