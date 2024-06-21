using System;
using System.Threading.Tasks;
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

        public VehicleMobileAppService(IRepository<VehicleGeolocation, Guid> vehicleGeolocationRepository,
                                       IRepository<Tablet, Guid> tabletRepository)
        {
            _vehicleGeolocationRepository = vehicleGeolocationRepository;
            _tabletRepository = tabletRepository;
        }

        public async Task UpdateVehicleGeolocation(UpdateVehicleGeolocationDto input)
        {
            var tablet = await _tabletRepository.GetAsync(input.TabletId);
            var vehicleGeolocation = await _vehicleGeolocationRepository.FirstOrDefaultAsync(x => x.VehicleId == tablet.VehicleId);
            if (vehicleGeolocation is not null)
            {
                vehicleGeolocation.Latitude = input.Latitude;
                vehicleGeolocation.Longitude = input.Longitude;
                await _vehicleGeolocationRepository.UpdateAsync(vehicleGeolocation);
            }
            else
            {
                await _vehicleGeolocationRepository.InsertAsync(new VehicleGeolocation(tablet.VehicleId, input.Latitude, input.Longitude, input.Accuracy));
            }
        }
    }
}
