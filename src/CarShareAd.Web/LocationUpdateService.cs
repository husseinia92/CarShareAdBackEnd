using CarShareAd.Advertisements;
using CarShareAd.Dashboard;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using NUglify.Helpers;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace CarShareAd.Web
{
    public class LocationUpdateService : BackgroundService
    {
        private readonly string _advertisementId;
        private readonly IHubContext<LocationHub> _hubContext;
        private readonly IDashboardAppService _dashboardAppService;
        private readonly IConfiguration _configuration; 
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IUtility _utility;

        public LocationUpdateService(IHubContext<LocationHub> hubContext,
            IDashboardAppService dashboardAppService, IConfiguration configuration,
            IAdvertisementAppService advertisementAppService, IUtility utility)
        {
            _hubContext = hubContext;
            _dashboardAppService = dashboardAppService;
            _configuration = configuration;
            _advertisementAppService = advertisementAppService;
            _utility = utility;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var clientConnections = ClientManager.GetAllClients();

                foreach (var client in clientConnections)
                {
                    var connectionId = client.Key;
                    var hubQueryData = client.Value;

                    if (hubQueryData != null)
                    {
                        if (Guid.TryParse(hubQueryData.AdvertisementId, out Guid adId))
                        {
                            var advertisement = await _advertisementAppService.GetAsync(adId);
                            var currentDate = DateTime.Now;
                            var filteredStartDate = advertisement.StartDate;

                            if (!string.IsNullOrWhiteSpace(hubQueryData.StartDate))
                            {
                                try
                                {
                                    filteredStartDate = DateTime.ParseExact(hubQueryData.StartDate,
                                        "yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture);
                                }
                                catch (Exception)
                                { }
                            }

                            var locations = await _dashboardAppService
                                .GetVehiclesGeoLocationAsync(adId, filteredStartDate, currentDate);
                            await _hubContext.Clients.Client(connectionId).SendAsync("ReceiveLocations", locations);

                            var tilesData = await _dashboardAppService
                                .GetAdvertisementStatisticsAsync(adId, filteredStartDate, currentDate);
                            if (tilesData != null)
                            {
                                tilesData.FormattedTotalAdTime = _utility.FormatAdTime(tilesData.TotalAdTimeInSeconds);
                                if (!string.IsNullOrWhiteSpace(hubQueryData.Language) 
                                    && hubQueryData.Language.ToUpper() == "AR")
                                {
                                    var localizedFormattedTotalAdTime = tilesData.FormattedTotalAdTime
                                        .Replace("second", "ثانية").Replace("minute", "دقيقة")
                                        .Replace("hour", "ساعة").Replace("day", "يوم");
                                    tilesData.FormattedTotalAdTime = localizedFormattedTotalAdTime;
                                }
                            }
                            await _hubContext.Clients.Client(connectionId).SendAsync("ReceiveTilesUpdate", tilesData);

                            var chartData = await _dashboardAppService.GetDailyStatisticsAsync(adId,
                                filteredStartDate, currentDate);
                            await _hubContext.Clients.Client(connectionId).SendAsync("ReceiveChartUpdate", chartData);
                        }
                    }
                }

                if (!int.TryParse(_configuration["Dashboard:LocationHubSyncEveryInSeconds"],
                    out int waitTime))
                {
                    waitTime = 30;
                }
                await Task.Delay(waitTime * 1000, stoppingToken);
            }
        }
    }
}

    