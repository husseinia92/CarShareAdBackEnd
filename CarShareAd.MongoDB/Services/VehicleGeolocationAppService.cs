using CarShareAd.MongoDB.Contracts;
using CarShareAd.Tablets;
using CarShareAd.VehicleGeolocations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Bson.IO;
using System.Net.Http.Json;
using System.Text.Json;
using System.Xml;
using Volo.Abp.DependencyInjection;

namespace CarShareAd.MongoDB.Services
{
    public class VehicleGeolocationAppService(IVehicleLocationRepository vehicleLocationRepository,
        IConfiguration configuration, ILogger<VehicleGeolocationAppService> logger) 
            : IVehicleGeolocationAppService, ISingletonDependency
    {
        private readonly IVehicleLocationRepository _vehicleLocationRepository = vehicleLocationRepository;
        private readonly IConfiguration _configuration = configuration;
        private readonly ILogger<VehicleGeolocationAppService> _logger = logger;

        public async Task CreateAsync(VehicleGeolocationDto input)
        {
            await _vehicleLocationRepository.CreateAsync(input);
        }

        public async Task<List<DailyUsageReport>> GetAnalyzeUsage(TabletUsageInputDto input)
        {
            if (!int.TryParse(_configuration["TabletAnalyzeUsage:OffThresholdMinutes"],
                out int offThresholdMinutes))
            {
                offThresholdMinutes = 15;
            }
            if (!int.TryParse(_configuration["TabletAnalyzeUsage:StartDayOffsetHours"],
                out int startDayOffsetHours))
            {
                startDayOffsetHours = 6;
            }

            const double EarthRadiusKm = 6371.0;    
            double totalDistance = 0.0;

            //var list = await _vehicleLocationRepository.ListAsync(
            //    new VehicleListGeolocationDto()
            //    {
            //        TabletId = input.TabletId,
            //        StartDate = input.StartDate,
            //        EndDate = input.EndDate
            //    });

            string filePath = @"C:\Work\Personal\data.txt";
            string fileContent = File.ReadAllText(filePath);
            var list = JsonSerializer.Deserialize<List<VehicleGeolocationDto>>(fileContent);

            list = [.. list.OrderBy(e => e.DateTime)];

            //try
            //{
            //    string listAsJson = Newtonsoft.Json.JsonConvert.SerializeObject(list, Newtonsoft.Json.Formatting.Indented);
            //    _logger.LogInformation($"Locations list: {listAsJson}");
            //}
            //catch (Exception)
            //{ }

            var reports = new List<DailyUsageReport>();
            var currentDay = input.StartDate.Date;

            while (currentDay <= input.EndDate.Date)
            {
                var dailyLogs = list
                    .Where(log => log.DateTime.Date == currentDay)
                    .OrderBy(log => log.DateTime)
                    .ToList();

                var report = new DailyUsageReport
                {
                    Date = currentDay
                };

                if (dailyLogs.Count != 0)
                {
                    var startTime = currentDay.AddHours(startDayOffsetHours); 
                    var endTime = currentDay.AddDays(1).AddSeconds(-1);

                    double totalOnHours = 0;
                    double totalOffHours = 0;
                    double totalOnMinutes = 0;
                    double totalOffMinutes = 0;

                    var logsInTimeRange = dailyLogs
                        .Where(log => log.DateTime >= startTime && log.DateTime < endTime)
                        .ToList();

                    report.CheckIn = logsInTimeRange.FirstOrDefault()!.DateTime;
                    report.CheckOut = logsInTimeRange.LastOrDefault()!.DateTime;

                    for (int i = 0; i < logsInTimeRange.Count - 1; i++)
                    {
                        var currentLog = logsInTimeRange[i];
                        var nextLog = logsInTimeRange[i + 1];

                        var timeDifference = nextLog.DateTime - currentLog.DateTime;

                        var period = new UsagePeriod
                        {
                            StartTime = currentLog.DateTime,
                            EndTime = nextLog.DateTime,
                            IsOn = timeDifference.TotalMinutes <= offThresholdMinutes
                        };

                        report.Periods.Add(period);

                        if (period.IsOn)
                        {
                            totalOnHours += period.DurationHours;
                            totalOnMinutes += period.DurationMinutes;
                        }
                        else
                        {
                            totalOffHours += period.DurationHours;
                            totalOffMinutes += period.DurationMinutes;
                        }

                        double latDiff = DegreesToRadians(double.Parse(nextLog.Latitude) - double.Parse(currentLog.Latitude));
                        double lonDiff = DegreesToRadians(double.Parse(nextLog.Longitude) - double.Parse(currentLog.Longitude));

                        double a = Math.Sin(latDiff / 2) * Math.Sin(latDiff / 2) +
                                   Math.Cos(DegreesToRadians(double.Parse(currentLog.Latitude))) 
                                   * Math.Cos(DegreesToRadians(double.Parse(nextLog.Latitude))) *
                                   Math.Sin(lonDiff / 2) * Math.Sin(lonDiff / 2);
                        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

                        double distance = EarthRadiusKm * c;
                        totalDistance += distance;
                    }

                    report.TotalOnHours = Math.Round(totalOnHours, 2);
                    report.TotalOffHours = Math.Round(totalOffHours, 2);
                    report.TotalOnMinutes = Math.Round(totalOnMinutes, 2);
                    report.TotalOffMinutes = Math.Round(totalOffMinutes, 2);
                    report.TotalDistance = Math.Round(totalDistance, 2);
                }
                else
                {
                    // If no logs for the day, set totals to 0
                    report.TotalOnHours = 0;
                    report.TotalOffHours = 0;
                    report.TotalOnMinutes = 0;
                    report.TotalOffMinutes = 0;
                    report.TotalDistance = 0;
                }

                reports.Add(report);
                currentDay = currentDay.AddDays(1);
            }

            return reports;
        }

        public async Task<VehicleGeolocationDto> GetAsync(string id)
        {
            return await _vehicleLocationRepository.GetAsync(id);
        }

        public async Task<List<VehicleGeolocationDto>> ListAsync(VehicleListGeolocationDto vehicleListGeolocationDto)
        {
            return await _vehicleLocationRepository.ListAsync(vehicleListGeolocationDto);
        }

        private static double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }
    }
}
