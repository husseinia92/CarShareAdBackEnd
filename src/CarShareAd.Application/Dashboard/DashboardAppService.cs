using CarShareAd.Advertisements;
using CarShareAd.Repositories;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Dashboard
{
    public class DashboardAppService : CarShareAdAppService, IDashboardAppService
    {
        private readonly ICarShareAdDapperRepository _dapperRepository;
        private readonly IRepository<Advertisement, Guid> _advertisementRepository;
        private readonly string format = "yyyy-MM-dd HH:mm:ss";

        public DashboardAppService(ICarShareAdDapperRepository dapperRepository,
            IRepository<Advertisement, Guid> advertisementRepository)
        {
            _dapperRepository = dapperRepository;
            _advertisementRepository = advertisementRepository;
        }

        public async Task<DashboardStatisticsDto?> GetAdvertisementStatisticsAsync(
            Guid? advertisementId,
            DateTime? startDate,
            DateTime? endDate)
        {
            var parameters = new
            {
                AdvertisementId = advertisementId,
                StartDate = startDate.GetValueOrDefault().ToString(format),
                EndDate = endDate.GetValueOrDefault().AddDays(1).ToString(format)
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
                StartDate = startDate.GetValueOrDefault().ToString(format),
                EndDate = endDate.GetValueOrDefault().ToString(format)
            };

            var result = await _dapperRepository.ExecuteIEnumerableStoredProcedureAsync<DapperDailyStatistics>("GetDailyStatistics", parameters);

            var dailyStatisticsList = new List<DailyStatisticsDto>();

            if (result.Any())
            {
                dailyStatisticsList = result.Select(row =>
                {
                    var formattedDate = row.TrackingDate.ToString("M/d/yyyy");
                    var shortDayOfWeek = row.TrackingDate.ToString("ddd");

                    return new DailyStatisticsDto
                    {
                        DayOfWeek = $"{shortDayOfWeek} {formattedDate}",
                        TotalFacesDisplayed = Convert.ToInt32(row.TotalCount)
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
                StartDate = startDate.GetValueOrDefault().ToString(format),
                EndDate = endDate.GetValueOrDefault().AddDays(1).ToString(format)
            };


            var result = await _dapperRepository.ExecuteIEnumerableStoredProcedureAsync<DapperLocation>("GetVehicleGeoLocations", parameters);
            var geoLocationsList = new List<LocationDto>();

            if (result.Any())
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

        public async Task<List<AdvertisementDto>> GetAdvertisements(Guid? advertiserId)
        {
            var currentDate = DateTime.Now;
            var queryable = await _advertisementRepository.GetQueryableAsync();
            var query = queryable.Where(adv => currentDate >= adv.StartDate && currentDate <= adv.EndDate && adv.IsDeleted == false)
                .WhereIf(advertiserId != null, e => e.AdvertiserId == advertiserId);
            var advertisements = await AsyncExecuter.ToListAsync(query);
            return ObjectMapper.Map<List<Advertisement>, List<AdvertisementDto>>([.. advertisements.OrderByDescending(e => e.CreationTime)]);
        }

        public async Task<AdvertisementDto> GetAdvertisement(Guid id)
        {
            var queryable = await _advertisementRepository.GetQueryableAsync();
            var query = queryable.Where(adv => adv.Id == id && adv.IsDeleted == false);
            var advertisement = await AsyncExecuter.FirstOrDefaultAsync(query);
            return ObjectMapper.Map<Advertisement, AdvertisementDto>(advertisement!);
        }
    }
}