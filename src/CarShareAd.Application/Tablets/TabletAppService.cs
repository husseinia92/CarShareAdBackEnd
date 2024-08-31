using AutoMapper.Internal;
using CarShareAd.Advertisements;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Enums;
using CarShareAd.Firebase.Contracts;
using CarShareAd.MongoDB.Contracts;
using CarShareAd.Notification;
using CarShareAd.Permissions;
using CarShareAd.Utilities;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Tablets
{
    [Authorize(CarShareAdPermissions.Tablets.Default)]
    public class TabletAppService :
    CrudAppService<
        Tablet,
        TabletDto,
        Guid,
        TabletSearchFilterDto,
        CreateTabletDto, UpdateTabletDto>,
    ITabletAppService
    {
        private readonly IVehicleAppService _vehicleAppService;
        private AdvertisementSetting _cachedSettings;
        private readonly IRepository<AdvertisementSetting> _advertisementSettingRepository;
        private readonly IConfiguration _configuration;
        private int _advertisementsStatusAbnormallyMinimumInSeconds;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IRepository<Vehicle> _vehicleRepository;
        private readonly IFirebaseCMService _firebaseCMService;
        private readonly IVehicleGeolocationAppService _vehicleGeolocationAppService;

        public TabletAppService(IRepository<Tablet, Guid> repository,
            IVehicleAppService vehicleAppService, IRepository<AdvertisementSetting> advertisementSettingRepository,
            IConfiguration configuration, IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IRepository<Vehicle> vehicleRepository,
            IFirebaseCMService firebaseCMService,
            IVehicleGeolocationAppService vehicleGeolocationAppService)
            : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Tablets.Default;
            GetListPolicyName = CarShareAdPermissions.Tablets.Default;
            UpdatePolicyName = CarShareAdPermissions.Tablets.Edit;
            DeletePolicyName = CarShareAdPermissions.Tablets.Delete;
            CreatePolicyName = CarShareAdPermissions.Tablets.Create;
            _vehicleAppService = vehicleAppService;
            _advertisementSettingRepository = advertisementSettingRepository;
            _configuration = configuration;
            _stringLocalizer = stringLocalizer;
            _vehicleRepository = vehicleRepository;
            _firebaseCMService = firebaseCMService;
            _vehicleGeolocationAppService = vehicleGeolocationAppService;
            LoadConfigurationValues().Wait();
        }

        [Authorize(CarShareAdPermissions.Tablets.Default)]
        public override async Task<PagedResultDto<TabletDto>> GetListAsync(TabletSearchFilterDto input)
        {
            PagedResultDto<VehicleDto> vehiclesDto = new();
            PagedResultDto<TabletDto> tabletsDto = new();
            List<TabletDto> allTabletsDto = [];
            int.TryParse(input.Filter, out int filter);

            var allTablets = await Repository.GetListAsync();
            allTabletsDto = ObjectMapper.Map<List<Tablet>, List<TabletDto>>(allTablets);
            var queryable = await Repository.GetQueryableAsync();
            var query = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
            tablet => tablet.UniqueNumber == filter
            || tablet.BrandName.ToLower().Contains(input.Filter!.Trim().ToLower()))
            .WhereIf(input.IsFilteringByVehicleId, t => t.VehicleId == input.VehicleId)
            .WhereIf(input.TabletNatureType == (int)TabletNatureType.Demo, t =>
            string.IsNullOrWhiteSpace(input.Filter) ? t.IsDemo == true :
            t.IsDemo == true && (t.UniqueNumber == filter
            || t.BrandName.ToLower().Contains(input.Filter!.Trim().ToLower())))
            .WhereIf(input.TabletNatureType == (int)TabletNatureType.Real, t =>
            string.IsNullOrWhiteSpace(input.Filter) ? t.IsDemo == false :
            t.IsDemo == false && (t.UniqueNumber == filter
            || t.BrandName.ToLower().Contains(input.Filter!.Trim().ToLower())))
            .OrderBy(tablet => input.Sorting ?? nameof(Tablet.UniqueNumber).ToLower());

            var count = await AsyncExecuter.CountAsync(input.IsAnyFilterApplied ? query : queryable);
            var tablets = await AsyncExecuter.ToListAsync(query.PageBy(input));

            var result = ObjectMapper.Map<List<Tablet>, List<TabletDto>>(tablets);
            var cts = new CancellationTokenSource();
            ParallelOptions parallelOptions = new()
            {
                MaxDegreeOfParallelism = 1,
                CancellationToken = cts.Token
            };

            await Parallel.ForEachAsync(allTabletsDto, parallelOptions, async (tablet, ct) =>
            {
                var vehicle = await _vehicleAppService.GetAsync(tablet.VehicleId);
                var tabletDto = allTabletsDto.FirstOrDefault(e => e.UniqueNumber == tablet.UniqueNumber);
                if (tabletDto != null)
                {
                    tabletDto.DriverName = vehicle.DriverName;
                    tabletDto.DriverPhoneNumber = vehicle.DriverPhoneNumber;
                    tabletDto.VehicleUniqueNumber = vehicle.UniqueNumber;
                }
            });

            await Parallel.ForEachAsync(result, parallelOptions, async (tablet, ct) =>
            {
                var vehicle = await _vehicleAppService.GetAsync(tablet.VehicleId);
                if (vehicle != null)
                {
                    tablet.DriverName = vehicle.DriverName;
                    tablet.DriverPhoneNumber = vehicle.DriverPhoneNumber;
                    tablet.VehicleUniqueNumber = vehicle.UniqueNumber;
                }
            });

            tabletsDto.Items = result;
            tabletsDto.TotalCount = count;
            List<TabletDto> tabletDtos = [];

            if (input != null && !string.IsNullOrWhiteSpace(input.Filter))
            {
                var vehicleSearchFilterDto = ObjectMapper.Map<TabletSearchFilterDto, VehicleSearchFilterDto>(input);
                vehicleSearchFilterDto.Sorting = "uniqueNumber desc";
                vehiclesDto = await _vehicleAppService.GetListAsync(vehicleSearchFilterDto);
                foreach (var vehicleDto in vehiclesDto.Items)
                {
                    var vehicle = await _vehicleAppService.GetVehicleByUniqueNumberAsync(vehicleDto.UniqueNumber);
                    var isAdded = tabletsDto.Items.Any(e => e.VehicleUniqueNumber == vehicle.UniqueNumber);
                    if (vehicle != null && !isAdded)
                    {
                        var listTabletDto = allTabletsDto
                            .Where(e => e.VehicleUniqueNumber == vehicle.UniqueNumber)
                            .WhereIf(input.TabletNatureType == (int)TabletNatureType.Demo,
                             t => t.IsDemo == true)
                            .WhereIf(input.TabletNatureType == (int)TabletNatureType.Real,
                             t => t.IsDemo == false)
                            .WhereIf(input.IsFilteringByVehicleId, t => t.VehicleId == input.VehicleId)
                            .ToList();

                        foreach (var item in listTabletDto)
                        {
                            tabletDtos.Add(new TabletDto()
                            {
                                DriverName = vehicle.DriverName,
                                DriverPhoneNumber = vehicle.DriverPhoneNumber,
                                VehicleUniqueNumber = vehicle.UniqueNumber,
                                UniqueNumber = item.UniqueNumber,
                                AdvertisementsLastSyncDate = item.AdvertisementsLastSyncDate,
                                BrandName = item.BrandName,
                                CreationTime = item.CreationTime,
                                InstallationPlacement = item.InstallationPlacement,
                                Status = item.Status,
                                CreatorId = item.CreatorId,
                                Id = item.Id,
                                LastModificationTime = item.LastModificationTime,
                                LastModifierId = item.LastModifierId,
                                LockModeStatus = item.LockModeStatus,
                                LockUnlockModeDate = item.LockUnlockModeDate
                            });
                        }
                    }
                }

                tabletsDto.Items = tabletsDto.Items.Concat(tabletDtos.AsEnumerable()).ToList();
                tabletsDto.TotalCount += tabletDtos.Count;
            }

            await Parallel.ForEachAsync(tabletsDto.Items, parallelOptions, async (tabletDto, ct) =>
            {
                var syncInfo = await GetAdvertisementsSyncInfoAsync(tabletDto);
                if (syncInfo != null)
                {
                    tabletDto.AdvertisementsSyncStatus = syncInfo.AdvertisementsSyncStatus;
                    tabletDto.HoursSinceLastAdvertisementsSync = syncInfo.HoursSinceLastAdvertisementsSync;
                }
            });

            List<TabletDto> orderedTablets = [];
            GeneralUtility utility = new();
            tabletsDto.Items = await utility.OrderListAsync(tabletsDto, input!.Sorting!);

            return tabletsDto;
        }

        [Authorize(CarShareAdPermissions.Tablets.Default)]
        public override async Task<TabletDto> GetAsync(Guid id)
        {
            var tablet = await Repository.GetAsync(id, true);
            var vehicle = await _vehicleAppService.GetAsync(tablet.VehicleId);
            var tabletDto = ObjectMapper.Map<Tablet, TabletDto>(tablet);
            tabletDto.VehicleUniqueNumber = vehicle.UniqueNumber;
            tabletDto.DriverPhoneNumber = vehicle.DriverPhoneNumber;
            tabletDto.DriverName = vehicle.DriverName;
            return tabletDto;
        }

        public override async Task<TabletDto> UpdateAsync(Guid id, UpdateTabletDto input)
        {
            var tablet = await Repository.GetAsync(id, true);
            var currentVehicle = await _vehicleRepository.GetAsync(v => v.Id == tablet.VehicleId);

            bool isDifferentVehicle = currentVehicle.UniqueNumber != input.VehicleUniqueNumber;
            Guid newVehicleId = Guid.Empty;

            if (isDifferentVehicle)
            {
                await HandleNewVehicleLogicAsync(id, input, tablet, newVehicleId);
            }

            await HandleCurrentVehicleLogicAsync(id, input, tablet, currentVehicle);
            await UpdateTabletAsync(tablet, input, newVehicleId);

            return ObjectMapper.Map<Tablet, TabletDto>(tablet);
        }

        private async Task HandleNewVehicleLogicAsync(Guid tabletId, UpdateTabletDto input,
            Tablet tablet, Guid newVehicleId)
        {
            var newVehicle = await (await _vehicleRepository.GetQueryableAsync())
                .Include(t => t.Tablets)
                .FirstOrDefaultAsync(e => e.UniqueNumber == input.VehicleUniqueNumber && !e.IsDeleted)
                ?? throw new WrongVehicleUniqueNumberException(input.VehicleUniqueNumber);

            newVehicleId = newVehicle.Id;
            bool isFirstActiveTablet = newVehicle.Tablets.Count == 0;

            if (!tablet.IsDemo)
            {
                var conflictingTablet = newVehicle.Tablets
                    .FirstOrDefault(e => e.Status == TabletStatus.Active &&
                                         !e.IsDeleted &&
                                         e.InstallationPlacement == input.InstallationPlacement);
                if (conflictingTablet != null)
                {
                    throw new WrongTabletInstallationPlacementException(conflictingTablet.UniqueNumber,
                        _stringLocalizer.GetString($"Enum:InstallationPlacement.{(int)conflictingTablet.InstallationPlacement}"));
                }
            }

            var updatedNewVehicleInfo = new UpdateVehicleTabletsDto()
            {
                DriverStatus = isFirstActiveTablet && input.Status == TabletStatus.Active 
                    ? DriverStatus.Active : newVehicle.Status,
                IsNewVehicle = true,
                TabletId = tabletId,
                VehicleId = newVehicleId
            };
            await _vehicleAppService.UpdateVehicleTabletsInfoAsync(updatedNewVehicleInfo);
        }

        private async Task HandleCurrentVehicleLogicAsync(Guid tabletId, UpdateTabletDto input,
            Tablet tablet, Vehicle currentVehicle)
        {
            var vehicleTablets = await GetTabletsByVehicleIdAsync(currentVehicle.Id);

            if (!vehicleTablets.Any(t => t.Status == TabletStatus.Active))
            {
                currentVehicle.Status = DriverStatus.InActive;
            }

            if (tablet.Status == TabletStatus.InActive && input.Status == TabletStatus.Active)
            {
                currentVehicle.Status = DriverStatus.Active;
            }

            if (!tablet.IsDemo)
            {
                var conflictingTablet = vehicleTablets
                    .FirstOrDefault(e => e.Status == TabletStatus.Active &&
                                         !e.IsDeleted &&
                                         e.InstallationPlacement == input.InstallationPlacement &&
                                         e.Id != tabletId);
                if (conflictingTablet != null)
                {
                    throw new WrongTabletInstallationPlacementException(conflictingTablet.UniqueNumber,
                        _stringLocalizer.GetString($"Enum:InstallationPlacement.{(int)conflictingTablet.InstallationPlacement}"));
                }
            }

            var updatedCurrentVehicleInfo = new UpdateVehicleTabletsDto()
            {
                DriverStatus = currentVehicle.Status,
                VehicleId = currentVehicle.Id
            };
            await _vehicleAppService.UpdateVehicleTabletsInfoAsync(updatedCurrentVehicleInfo);
        }

        private async Task UpdateTabletAsync(Tablet tablet, UpdateTabletDto input,
            Guid newVehicleId)
        {
            bool originalEnableUnlockMode = tablet.EnableUnlockMode;

            tablet.VehicleId = newVehicleId == Guid.Empty ? tablet.VehicleId : newVehicleId;
            tablet.BrandName = input.BrandName;
            tablet.InstallationPlacement = input.InstallationPlacement;
            tablet.Status = input.Status;

            if (originalEnableUnlockMode != input.EnableUnlockMode)
            {
                tablet.EnableUnlockMode = input.EnableUnlockMode;
                tablet.EnableUnlockModeDate = DateTime.Now;
            }

            await Repository.UpdateAsync(tablet, true);
        }


        [Authorize(CarShareAdPermissions.Tablets.Default)]
        public async Task<List<TabletDto>> GetTabletsByVehicleIdAsync(Guid id)
        {
            var tablets = await Repository.GetListAsync(e => e.VehicleId == id
                && !e.IsDeleted, true);
            return ObjectMapper.Map<List<Tablet>, List<TabletDto>>(tablets);
        }

        [Authorize(CarShareAdPermissions.Tablets.Delete)]
        public override async Task DeleteAsync(Guid id)
        {
            var tablet = await Repository.GetAsync(id, true);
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

            await base.DeleteAsync(id);
            string topic = tablet.IsDemo
                             ? _configuration.GetSection("Firebase:DemoTopic").Value!
                             : _configuration.GetSection("Firebase:Topic").Value!;
            await _firebaseCMService.UnRegisterToTopic(tablet.FireBaseRegistrationToken, topic);
        }

        [Authorize(CarShareAdPermissions.Tablets.Delete)]
        public async Task FlushTabletAdvertisementsAsync(Guid id)
        {
            try
            {
                var tablet = await Repository.GetAsync(id) ?? throw new InvalidTabletIdException();
                var notification = new EntityChangeNotification()
                {
                    Id = id,
                    EntityType = NotificationEntityType.Tablet,
                    NotificationType = NotificationType.Flush
                };

                await _firebaseCMService.SendNotificationByToken(tablet.FireBaseRegistrationToken,
                    notification);
            }
            catch (Exception)
            {
                throw new InvalidTabletIdException();
            }
        }

        [Authorize(CarShareAdPermissions.Tablets.Default)]
        public async Task<List<TabletDto>> GetAllTabletsAsync()
        {
            var queryable = await Repository.GetQueryableAsync();
            var tablets = await AsyncExecuter.ToListAsync(queryable);
            return ObjectMapper.Map<List<Tablet>, List<TabletDto>>(tablets);
        }

        [Authorize(CarShareAdPermissions.Tablets.Delete)]
        public async Task Reset(Guid id)
        {
            try
            {
                var tablet = await Repository.GetAsync(id) ?? throw new InvalidTabletIdException();
                var notification = new EntityChangeNotification()
                {
                    Id = id,
                    EntityType = NotificationEntityType.Tablet,
                    NotificationType = NotificationType.Reset
                };

                await _firebaseCMService.SendNotificationByToken(tablet.FireBaseRegistrationToken,
                    notification);
            }
            catch (Exception)
            {
                throw new InvalidTabletIdException();
            }
        }

        private async Task<AdvertisementsSyncInfoDto> GetAdvertisementsSyncInfoAsync(TabletDto tabletDto)
        {
            int secondsSyncRound = _cachedSettings.DurationBetweenAdvertisementsSyncInSeconds;

            if (secondsSyncRound == 0)
            {
                secondsSyncRound = _cachedSettings.DefaultDurationUpdateSyncInSeconds;
            }

            DateTime nextSync = tabletDto.AdvertisementsLastSyncDate.AddSeconds(secondsSyncRound);
            TimeSpan timeUntilNextSync = nextSync - DateTime.Now;

            if (timeUntilNextSync >= TimeSpan.Zero)
            {
                return new AdvertisementsSyncInfoDto()
                {
                    AdvertisementsSyncStatus = AdvertisementsSyncStatus.Normally,
                    HoursSinceLastAdvertisementsSync = (DateTime.Now - tabletDto.AdvertisementsLastSyncDate).TotalHours.ToString("0.00")
                };
            }
            else if (Math.Abs(timeUntilNextSync.TotalSeconds) >= _advertisementsStatusAbnormallyMinimumInSeconds)
            {
                if (tabletDto.AdvertisementsLastSyncDate == DateTime.MinValue)
                {
                    return new AdvertisementsSyncInfoDto()
                    {
                        AdvertisementsSyncStatus = AdvertisementsSyncStatus.WaitingFirstSync,
                        HoursSinceLastAdvertisementsSync = _stringLocalizer.GetString("UnavailableAdvertisementsSync")
                    };
                }
                return new AdvertisementsSyncInfoDto()
                {
                    AdvertisementsSyncStatus = AdvertisementsSyncStatus.Abnormally,
                    HoursSinceLastAdvertisementsSync = (DateTime.Now - tabletDto.AdvertisementsLastSyncDate).TotalHours.ToString("0.00")
                };
            }
            else
            {
                return new AdvertisementsSyncInfoDto()
                {
                    AdvertisementsSyncStatus = AdvertisementsSyncStatus.Overdue,
                    HoursSinceLastAdvertisementsSync = (DateTime.Now - tabletDto.AdvertisementsLastSyncDate).TotalHours.ToString("0.00")
                };
            }
        }

        private async Task LoadConfigurationValues()
        {
            if (!int.TryParse(_configuration["Advertisements:SyncStatusAbnormallyRangeIsGreaterThan_Seconds"],
                out _advertisementsStatusAbnormallyMinimumInSeconds))
            {
                throw new Exception("Failed to load advertisements sync status configuration value");
            }

            _cachedSettings = await _advertisementSettingRepository.FirstOrDefaultAsync();
            if (_cachedSettings == null)
            {
                throw new Exception("Failed to load advertisements settings");
            }
            else
            {
                if (_cachedSettings.DefaultDurationUpdateSyncInSeconds <= 0)
                {
                    if (_cachedSettings.DurationBetweenAdvertisementsSyncInSeconds <= 0)
                    {
                        throw new Exception("Invalid advertisements settings values");
                    }
                }
            }
        }
    }
}
    