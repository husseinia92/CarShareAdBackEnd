using AutoMapper.Internal.Mappers;
using CarShareAd.Enums;
using CarShareAd.Firebase.Contracts;
using CarShareAd.Vehicles;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Tablets
{
    public class TabletSharedAppService : CarShareAdAppService, ITabletSharedAppService
    {
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IVehicleAppService _vehicleAppService;
        private readonly IConfiguration _configuration;
        private readonly IFirebaseCMService _firebaseCMService;

        public TabletSharedAppService(IRepository<Tablet, Guid> tabletRepository,
            IVehicleAppService vehicleAppService, IConfiguration configuration,
            IFirebaseCMService firebaseCMService)
        {
            _tabletRepository = tabletRepository;
            _vehicleAppService = vehicleAppService;
            _configuration = configuration;
            _firebaseCMService = firebaseCMService;
        }

        public async Task DeleteAsync(Guid id)
        {
            var tablet = await _tabletRepository.GetAsync(id, true);
            var vehicleTablets = await GetTabletsByVehicleIdAsync(tablet.VehicleId);
            if (!vehicleTablets.Any(t => t.Status == TabletStatus.Active && t.Id != id))
            {
                await _vehicleAppService.UpdateVehicleTabletsInfoAsync(
                   new UpdateVehicleTabletsDto()
                   {
                       DriverStatus = DriverStatus.InActive,
                       VehicleId = tablet.VehicleId
                   });
            }

            await _tabletRepository.DeleteAsync(id);
            string topic = tablet.IsDemo
                             ? _configuration.GetSection("Firebase:DemoTopic").Value!
                             : _configuration.GetSection("Firebase:Topic").Value!;
            await _firebaseCMService.UnRegisterToTopic(tablet.FireBaseRegistrationToken, topic);
        }

        public async Task<List<TabletDto>> GetTabletsByVehicleIdAsync(Guid id)
        {
            var tablets = await _tabletRepository.GetListAsync(e => e.VehicleId == id
                && !e.IsDeleted, true);
            return ObjectMapper.Map<List<Tablet>, List<TabletDto>>(tablets);
        }
    }
}
