using CarShareAd.Dashboard;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CarShareAd.Web
{
    public class LocationUpdateService : BackgroundService
    {
        private readonly string _advertisementId;
        private readonly IHubContext<LocationHub> _hubContext;
        private readonly IDashboardAppService _dashboardAppService;
        private IConfiguration _configuration; 

        public LocationUpdateService(IHubContext<LocationHub> hubContext,
            IDashboardAppService dashboardAppService, IConfiguration configuration)
        {
            _hubContext = hubContext;
            _dashboardAppService = dashboardAppService;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var clientConnections = ClientManager.GetAllClients();

                foreach (var client in clientConnections)
                {
                    var connectionId = client.Key;
                    var advertisementId = client.Value;

                    if (Guid.TryParse(advertisementId, out Guid adId))
                    {
                        if (!int.TryParse(_configuration["Dashboard:LiveLocationsInHours"],
                            out int liveLocationInHours))
                        {
                            liveLocationInHours = 1;
                        }
                        var locations = await _dashboardAppService
                            .GetVehiclesGeoLocationLiveAsync(adId, DateTime.Now.AddHours(-liveLocationInHours), DateTime.Now);
                        await _hubContext.Clients.Client(connectionId).SendAsync("ReceiveLocations", locations);
                    }
                }

                if (!int.TryParse(_configuration["Dashboard:LocationHubSyncEveryInMinutes"],
                    out int waitTime))
                {
                    waitTime = 2;
                }
                await Task.Delay(waitTime * 60 * 1000, stoppingToken);
            }
        }
    }
}

    