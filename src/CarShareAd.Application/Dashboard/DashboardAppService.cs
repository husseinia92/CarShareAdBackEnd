using CarShareAd.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace CarShareAd.Dashboard
{
    public class DashboardAppService : CarShareAdAppService, IDashboardAppService
    {
        private readonly ICarShareAdDapperRepository _dapperRepository;
        public DashboardAppService(ICarShareAdDapperRepository dapperRepository)
        {
            _dapperRepository = dapperRepository;
        }

        public async Task<DashboardStatisticsDto?> GetAdvertisementStatisticsAsync(
            Guid? advertisementId,
            DateTime? startDate,
            DateTime? endDate)
        {
            var parameters = new
            {
                AdvertisementId = advertisementId,
                StartDate = startDate,
                EndDate = endDate
            };

            var result = await _dapperRepository.ExecuteStoredProcedureAsync<DashboardStatisticsDto>("GetAdvertisementStatistics", parameters);

            return result;
        }
        public async Task<List<DailyStatisticsDto>> GetDailyStatisticsAsync(
            Guid? advertisementId,
            DateTime? startDate,
            DateTime? endDate)
        {
            var parameters = new
            {
                AdvertisementId = advertisementId,
                StartDate = startDate,
                EndDate = endDate
            };

            var result = await _dapperRepository.ExecuteIEnumerableStoredProcedureAsync<dynamic>("GetDailyStatistics", parameters);

            var dailyStatisticsList = new List<DailyStatisticsDto>();

            if (result.Count() > 0)
            {
                dailyStatisticsList = result.Select(row =>
                {
                    return new DailyStatisticsDto
                    {
                        DayOfWeek = row.DayOfWeek,
                        TotalFacesDisplayed = Convert.ToInt32(row.TotalFacesDisplayed)
                    };
                }).ToList();
            }
            return dailyStatisticsList;
        }

        public async Task<List<LocationDto>> GetVehiclesGeoLocationAsync(
            Guid? advertisementId,
            DateTime? startDate,
            DateTime? endDate)
        {
            var parameters = new
            {
                AdvertisementId = advertisementId,
                StartDate = startDate,
                EndDate = endDate
            };


            var result = await _dapperRepository.ExecuteIEnumerableStoredProcedureAsync<dynamic>("GetVehicleGeoLocations", parameters);
            var geoLocationsList = new List<LocationDto>();
            if (result.Count() > 0)
            {
                geoLocationsList = result.Select(row =>
                {
                    return new LocationDto
                    {
                        Lat = Convert.ToDouble(row.Latitude),
                        Lng = Convert.ToDouble(row.Longitude)
                    };
                }).ToList();
            }
            return geoLocationsList;
        }
    }
}