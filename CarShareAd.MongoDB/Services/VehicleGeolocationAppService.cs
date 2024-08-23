using CarShareAd.MongoDB.Contracts;
using CarShareAd.Tablets;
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

        public async Task<List<DailyUsageReport>> GetAnalyzeUsage(TabletUsageInputDto input)
        {
            var list = await _vehicleLocationRepository.ListAsync(
                new VehicleListGeolocationDto()
                {
                    TabletId = input.TabletId,
                    StartDate = input.StartDate,
                    EndDate = input.EndDate
                });
            list = [.. list.OrderBy(e => e.DateTime)];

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
                    var startTime = currentDay.AddHours(6); // 6 AM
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
                            IsOn = timeDifference.TotalMinutes <= 15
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
                    }

                    report.TotalOnHours = Math.Round(totalOnHours, 2);
                    report.TotalOffHours = Math.Round(totalOffHours, 2);
                    report.TotalOnMinutes = Math.Round(totalOnMinutes, 2);
                    report.TotalOffMinutes = Math.Round(totalOffMinutes, 2);
                }
                else
                {
                    // If no logs for the day, set totals to 0
                    report.TotalOnHours = 0;
                    report.TotalOffHours = 0;
                    report.TotalOnMinutes = 0;
                    report.TotalOffMinutes = 0;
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
    }
}
