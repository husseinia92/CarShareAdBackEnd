using CarShareAd.Enums;
using CarShareAd.Firebase.Contracts;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Tablets
{
    [Authorize]
    [RemoteService(IsEnabled = false)]
    public class TabletMobileAppService : CarShareAdAppService, ITabletMobileAppService
    {
        private readonly IRepository<Vehicle> _vehicleRepository;
        private readonly IFirebaseCMService _firebaseCMService;
        private readonly ITabletSharedAppService _tabletSharedAppService;
        private readonly IRepository<Tablet> _tabletRepository;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IConfiguration _configuration;

        public TabletMobileAppService(IRepository<Vehicle> vehicleRepository,
            IFirebaseCMService firebaseCMService, ITabletSharedAppService tabletSharedAppService,
            IRepository<Tablet> tabletRepository,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IConfiguration configuration)
        {
            _vehicleRepository = vehicleRepository;
            _firebaseCMService = firebaseCMService;
            _tabletSharedAppService = tabletSharedAppService;
            _tabletRepository = tabletRepository;
            _stringLocalizer = stringLocalizer;
            _configuration = configuration;
        }

        public async Task<TabletMobileDto> CreateAsync(CreateTabletDto input)
        {
            string notTopic = input.IsDemo ? _configuration["Firebase:DemoTopic"]! : _configuration["Firebase:Topic"]!;
            var vehicle = await (await _vehicleRepository.GetQueryableAsync())
                      .Include(t => t.Tablets)
                      .FirstOrDefaultAsync(e => e.UniqueNumber == input.VehicleUniqueNumber 
                      && !e.IsDeleted)
                      ?? throw new WrongVehicleUniqueNumberException(input.VehicleUniqueNumber);

            if (!input.IsDemo)
            {
                var sameplaceTablet = vehicle.Tablets.Where(e => e.Status == TabletStatus.Active 
                    && !e.IsDeleted && e.InstallationPlacement == input.InstallationPlacement)
                    .FirstOrDefault();

                if (sameplaceTablet != null)
                {
                    throw new WrongTabletInstallationPlacementException(sameplaceTablet.UniqueNumber,
                        _stringLocalizer.GetString($"Enum:InstallationPlacement" +
                        $".{(int)sameplaceTablet.InstallationPlacement}"));
                }

                if (!Enum.IsDefined(typeof(InstallationPlacement), input.InstallationPlacement) 
                    || input.InstallationPlacement == InstallationPlacement.VirtualDemo)
                {
                    throw new WrongInstallationPlacementValueException();
                }
            }  
            else
            {
                input.InstallationPlacement = InstallationPlacement.VirtualDemo;
            }

            var tablet = await _tabletRepository.InsertAsync(new Tablet()
            {
                BrandName = input.BrandName,
                InstallationPlacement = input.InstallationPlacement,
                Status = TabletStatus.Active,
                VehicleId = vehicle.Id,
                FireBaseRegistrationToken = input.FireBaseRegistrationToken,
                IsDemo = input.IsDemo
            }, true);

            if (vehicle.Status == DriverStatus.InActive)
            {
                vehicle.Status = DriverStatus.Active;
                vehicle.WorkingEndDate = DateTime.MinValue;
                await _vehicleRepository.UpdateAsync(vehicle, true);
            }

            await _firebaseCMService.RegisterToTopic(input.FireBaseRegistrationToken, notTopic);
            return ObjectMapper.Map<Tablet, TabletMobileDto>(tablet);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _tabletSharedAppService.DeleteAsync(id);
        }

        public async Task<IEnumerable<InstallationPlacementDto>> GetInstallationPlacementValues()
        {
            var values = Enum.GetValues(typeof(InstallationPlacement))
                .Cast<InstallationPlacement>();
            var placementDtos = values.Select(v => new InstallationPlacementDto
            {
                Id = (int)v,
                Name = _stringLocalizer.GetString($"Enum:InstallationPlacement.{(int)v}")
            });
            return await Task.FromResult(placementDtos.ToList());
        }

        public async Task<bool> UpdateRegistrationToken(UpdateRegistrationTokenDto input)
        {
            var tablet = await _tabletRepository
                .FirstOrDefaultAsync(e => e.Id == input.TabletId && !e.IsDeleted && e.Status == TabletStatus.Active)
                ?? throw new InvalidTabletIdException();

            string topic = tablet.IsDemo
                ? _configuration.GetSection("Firebase:DemoTopic").Value!
                : _configuration.GetSection("Firebase:Topic").Value!;

            await _firebaseCMService.UnRegisterToTopic(tablet.FireBaseRegistrationToken, topic);
            tablet.FireBaseRegistrationToken = input.FireBaseRegistrationToken;
            await _firebaseCMService.RegisterToTopic(input.FireBaseRegistrationToken, topic);

            return true;
        }
    }
}
