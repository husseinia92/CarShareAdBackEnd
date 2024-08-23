using System;
using System.Threading.Tasks;
using CarShareAd.MongoDB.Contracts;
using CarShareAd.Tablets;
using CarShareAd.VehicleGeolocations;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Vehicles
{
    [Authorize]
    [RemoteService(IsEnabled = false)]
    public class VehicleMobileAppService : CarShareAdAppService, IVehicleMobileAppService
    {
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IRepository<VehicleGeolocation, Guid> _vehicleGeolocationRepository;
        private readonly IVehicleGeolocationAppService _vehicleGeolocationAppService;

        public VehicleMobileAppService(IRepository<VehicleGeolocation, Guid> vehicleGeolocationRepository,
                                       IRepository<Tablet, Guid> tabletRepository, IVehicleGeolocationAppService vehicleGeolocationAppService)
        {
            _vehicleGeolocationRepository = vehicleGeolocationRepository;
            _tabletRepository = tabletRepository;
            _vehicleGeolocationAppService = vehicleGeolocationAppService;   
        }

        public async Task UpdateVehicleGeolocation(UpdateVehicleGeolocationDto input)
        {
            var tablet = await _tabletRepository.GetAsync(input.TabletId);
            if (!double.TryParse(input.Latitude, out double lat)) 
            {
                throw new InvalidVehicleGeolocationLatitudeException(input.Latitude);
            }
            if (!double.TryParse(input.Longitude, out double longitude))
            {
                throw new InvalidVehicleGeolocationLongitudeException(input.Longitude);
            }
            var vehicleGeolocation = await _vehicleGeolocationRepository.FirstOrDefaultAsync(x => x.VehicleId == tablet.VehicleId);
            if (vehicleGeolocation is not null)
            {
                vehicleGeolocation.Latitude = input.Latitude;
                vehicleGeolocation.Longitude = input.Longitude;
                vehicleGeolocation.Accuracy = input.Accuracy;
                await _vehicleGeolocationRepository.UpdateAsync(vehicleGeolocation, true);
            }
            else
            {
                var vehicleLocation = ObjectMapper.Map<UpdateVehicleGeolocationDto, VehicleGeolocation>(input);
                vehicleLocation.VehicleId = tablet.VehicleId;
                await _vehicleGeolocationRepository.InsertAsync(vehicleLocation, true);
            }

            try
            {
                var vehicleLocation = ObjectMapper.Map<UpdateVehicleGeolocationDto, VehicleGeolocationDto>(input);
                vehicleLocation.VehicleId = tablet.VehicleId;
                await _vehicleGeolocationAppService.CreateAsync(vehicleLocation);
            }
            catch (Exception)
            { }
        }
    }
}
