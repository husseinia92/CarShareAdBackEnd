using CarShareAd.Dashboard;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CarShareAd.Web
{
    public class LocationUpdateService : BackgroundService
    {
        private readonly IHubContext<LocationHub> _hubContext;
        private Random _random = new Random();
        private LocationDto[] _baseLocations = new LocationDto[]
        {
        new LocationDto { Lat = 31.965921, Lng = 35.868933 },
        new LocationDto { Lat = 31.972037, Lng = 35.823957 },
        new LocationDto { Lat = 31.967860, Lng = 35.855252 },
        new LocationDto { Lat = 31.997860, Lng = 35.859252 },
        new LocationDto { Lat = 31.9817, Lng = 35.8434 },
        new LocationDto { Lat = 32.0189, Lng = 35.8819 },
        new LocationDto { Lat = 31.867860, Lng = 35.755252 },
        new LocationDto { Lat = 31.9307, Lng = 35.9608 }
        };
        public LocationUpdateService(IHubContext<LocationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {

                await _hubContext.Clients.All.SendAsync("ReceiveLocations", GetLocations());

                await Task.Delay(10000, stoppingToken);
            }
        }

        private Task<IEnumerable<LocationDto>> GetLocations()
        {
            var locations = new List<LocationDto>();

            foreach (var baseLocation in _baseLocations)
            {
                var latOffset = (_random.NextDouble() * 0.002) - 0.001;
                var lngOffset = (_random.NextDouble() * 0.002) - 0.001;

                var location = new LocationDto
                {
                    Lat = baseLocation.Lat + latOffset,
                    Lng = baseLocation.Lng + lngOffset
                };
                locations.Add(location);
            }

            return Task.FromResult<IEnumerable<LocationDto>>(locations);
        }
    }
}

