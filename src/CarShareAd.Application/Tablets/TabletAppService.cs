using AutoMapper.Internal;
using CarShareAd.Enums;
using CarShareAd.Firebase.Contracts;
using CarShareAd.Permissions;
using CarShareAd.Utilities;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json.Linq;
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
        private readonly IRepository<Vehicle> _vehicleRepository;
        private readonly IFirebaseCMService firebaseCMService;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;

        public TabletAppService(IRepository<Tablet, Guid> repository,
            IVehicleAppService vehicleAppService, IRepository<Vehicle> vehicleRepository, IFirebaseCMService firebaseCMService,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer) : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Tablets.Default;
            GetListPolicyName = CarShareAdPermissions.Tablets.Default;
            UpdatePolicyName = CarShareAdPermissions.Tablets.Edit;
            DeletePolicyName = CarShareAdPermissions.Tablets.Delete;
            CreatePolicyName = CarShareAdPermissions.Tablets.Create;
            _vehicleAppService = vehicleAppService;
            _vehicleRepository = vehicleRepository;
            this.firebaseCMService = firebaseCMService;
            _stringLocalizer = stringLocalizer;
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
            .WhereIf(input.IsFilteringByVehicleId, tablet => tablet.VehicleId == input.VehicleId)
            .OrderBy(tablet => input.Sorting ?? nameof(Tablet.UniqueNumber).ToLower())
            .PageBy(input);

            var count = await AsyncExecuter
                .CountAsync(input.IsAnyFilterApplied ? query : queryable);
            var tablets = await AsyncExecuter.ToListAsync(query);

            var result = ObjectMapper.Map<List<Tablet>, List<TabletDto>>(tablets);
            var cts = new CancellationTokenSource();
            ParallelOptions parallelOptions = new()
            {
                MaxDegreeOfParallelism = 1,
                CancellationToken = cts.Token
            };

            await Parallel.ForEachAsync(allTabletsDto, parallelOptions, async (tablet, ct) =>
            {
                var vehicle = await _vehicleAppService.GetAsync(Guid.Parse(tablet.DriverName));
                var tabletDto = allTabletsDto
                    .FirstOrDefault(e => e.UniqueNumber == tablet.UniqueNumber);
                if (tabletDto != null)
                {
                    tabletDto.DriverName = vehicle.DriverName;
                    tabletDto.DriverPhoneNumber = vehicle.DriverPhoneNumber;
                    tabletDto.VehicleUniqueNumber = vehicle.UniqueNumber;
                }
            });

            await Parallel.ForEachAsync(result, parallelOptions, async (tablet, ct) =>
            {
                var vehicle = await _vehicleAppService.GetAsync(Guid.Parse(tablet.DriverName));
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
                var vehicleSearchFilterDto = ObjectMapper
                .Map<TabletSearchFilterDto, VehicleSearchFilterDto>(input);
                vehicleSearchFilterDto.Sorting = "uniqueNumber desc";
                vehiclesDto = await _vehicleAppService.GetListAsync(vehicleSearchFilterDto);
                foreach (var vehicleDto in vehiclesDto.Items)
                {
                    var vehicle = await _vehicleAppService
                        .GetVehicleByUniqueNumberAsync(vehicleDto.UniqueNumber);
                    var isAdded = tabletsDto.Items
                        .Any(e => e.VehicleUniqueNumber == vehicle.UniqueNumber);
                    if (vehicle != null && !isAdded)
                    {
                        var listTabletDto = allTabletsDto
                        .Where(e => e.VehicleUniqueNumber == vehicle.UniqueNumber).ToList();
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
                                LastModifierId = item.LastModifierId
                            });
                        }
                    }
                }

                tabletsDto.Items = tabletsDto.Items.Concat(tabletDtos.AsEnumerable()).ToList();
                tabletsDto.TotalCount += tabletDtos.Count;
            }

            List<TabletDto> orderedTablets = [];
            GeneralUtility utility = new();
            orderedTablets = await utility.OrderListAsync(tabletsDto, input.Sorting);
            tabletsDto.Items = orderedTablets;

            return tabletsDto;
        }

        [Authorize(CarShareAdPermissions.Tablets.Default)]
        public override async Task<TabletDto> GetAsync(Guid id)
        {
            var tablet = await Repository.GetAsync(id, true);
            var vehicle = await _vehicleAppService.GetAsync(tablet.VehicleId);
            var tabletDto = ObjectMapper.Map<Tablet, TabletDto>(tablet);
            tabletDto.VehicleUniqueNumber = vehicle.UniqueNumber;
            return tabletDto;
        }

        [Authorize(CarShareAdPermissions.Tablets.Create)]
        public override async Task<TabletDto> CreateAsync(CreateTabletDto input)
        {
            var vehicle = await _vehicleRepository
                    .FirstOrDefaultAsync(e => e.UniqueNumber == input.VehicleUniqueNumber && !e.IsDeleted
                    && e.Status == DriverStatus.Active)
                           ?? throw new WrongVehicleUniqueNumberException(input.VehicleUniqueNumber);

            var tablets = await GetTabletsByVehicleIdAsync(vehicle.Id);
            if (tablets.Any(e => e.Status == TabletStatus.Active && e.InstallationPlacement == input.InstallationPlacement))
            {
                throw new WrongTabletInstallationPlacementException();
            }

            if (!Enum.IsDefined(typeof(InstallationPlacement), input.InstallationPlacement))
            {
                throw new WrongInstallationPlacementException();
            }

            vehicle.TabletsCount++;

            var tablet = await Repository.InsertAsync(new Tablet()
            {
                AdvertisementsLastSyncDate = DateTime.Now,
                BrandName = input.BrandName,
                InstallationPlacement = input.InstallationPlacement,
                Status = TabletStatus.Active,
                VehicleId = vehicle.Id,
                FireBaseRegistrationToken = input.FireBaseRegistrationToken
            }, true);
            await firebaseCMService.RegisterToTopic(input.FireBaseRegistrationToken, "CarShareAdd");
            return ObjectMapper.Map<Tablet, TabletDto>(tablet);
        }

        public override async Task<TabletDto> UpdateAsync(Guid id, UpdateTabletDto input)
        {
            var tablet = await Repository.GetAsync(id, true);
            var currentVehicle = await _vehicleAppService.GetAsync(tablet.VehicleId);
            int oldUniqueNumber = tablet.UniqueNumber;
            Guid oldVehicleId = tablet.VehicleId;
            Guid newVehicleId = Guid.Empty;
            bool isDifferentVehicle = false;
            bool needToUpdateCurrentVehicle = false;
            isDifferentVehicle = currentVehicle.UniqueNumber != input.VehicleUniqueNumber;

            #region New Vehicle
            if (isDifferentVehicle)
            {
                var newVehicle = await _vehicleAppService
                    .GetVehicleByUniqueNumberAsync(input.VehicleUniqueNumber)
                    ?? throw new WrongVehicleUniqueNumberException(input.VehicleUniqueNumber);
                if (input.Status != TabletStatus.Active) throw new WrongTabletStatusException();

                newVehicleId = newVehicle.Id;
                bool isFirstActiveTablet = newVehicle.TabletsCount == 0;

                // Increase tablets count for the new vehicle if the new status is active
                // And link tablet with the new vehicle
                var updatedNewVehicleInfo = new UpdateVehicleTabletsDto()
                {
                    DriverStatus = isFirstActiveTablet ? DriverStatus.Active : newVehicle.Status,
                    TabletsCount = newVehicle.TabletsCount + 1,
                    IsNewVehicle = true,
                    TabletId = id,
                    VehicleId = newVehicleId
                };
                await _vehicleAppService.UpdateVehicleTabletsInfoAsync(updatedNewVehicleInfo);
            }
            #endregion

            #region Current Vehicle
            var vehicleTablets = await GetTabletsByVehicleIdAsync(oldVehicleId);
            var tabletToUpdate = vehicleTablets.FirstOrDefault(t => t.Id == id);
            // Check if the tablet was the last active one associated with the current vehicle
            // If it's the case, mark driver status as inactive
            // And set working hours end to datetime now inside the UpdateVehicleTabletsInfoAsync
            if (!vehicleTablets.Any(t => t.Status == TabletStatus.Active && t.Id != id))
            {
                currentVehicle.Status = DriverStatus.InActive;
                needToUpdateCurrentVehicle = true;
            }

            if (isDifferentVehicle)
            {
                // Reduce tablets count for the current vehicle if the tablet assigned for different vehicle
                currentVehicle.TabletsCount--;
                needToUpdateCurrentVehicle = true;
            }
            else
            {
                if (tabletToUpdate != null)
                {
                    if (tabletToUpdate.Status == TabletStatus.Active)
                    {
                        // Reduce tablets count for the current vehicle if the new status is inactive
                        // Or the tablet assigned for different vehicle
                        if (input.Status == TabletStatus.InActive)
                        {
                            currentVehicle.TabletsCount--;
                            needToUpdateCurrentVehicle = true;
                        }
                    }
                    if (tabletToUpdate.Status == TabletStatus.InActive)
                    {
                        // Increase tablets count for the current vehicle if tablet status is active
                        if (input.Status == TabletStatus.Active)
                        {
                            currentVehicle.TabletsCount++;
                            currentVehicle.Status = DriverStatus.Active;
                            needToUpdateCurrentVehicle = true;
                        }
                    }
                }
            }

            if (needToUpdateCurrentVehicle)
            {
                var updatedCurrentVehicleInfo = new UpdateVehicleTabletsDto()
                {
                    DriverStatus = currentVehicle.Status,
                    TabletsCount = currentVehicle.TabletsCount,
                    VehicleId = oldVehicleId
                };
                await _vehicleAppService.UpdateVehicleTabletsInfoAsync(updatedCurrentVehicleInfo);
            }
            #endregion

            #region Update Tablet
            // Fill updated info
            tablet.VehicleId = newVehicleId == Guid.Empty ? oldVehicleId : newVehicleId;
            tablet.BrandName = input.BrandName;
            tablet.InstallationPlacement = input.InstallationPlacement;
            tablet.Status = input.Status;
            await Repository.UpdateAsync(tablet, true);
            #endregion

            return ObjectMapper.Map<Tablet, TabletDto>(tablet);
        }

        [Authorize(CarShareAdPermissions.Tablets.Create)]
        public async Task UpdateRegistrationToken(UpdateRegistrationTokenDto input)
        {
            var tablet = await Repository.GetAsync(input.TabletId, false);
            await firebaseCMService.UnRegisterToTopic(tablet.FireBaseRegistrationToken, "CarShareAdd");
            tablet.FireBaseRegistrationToken = input.FireBaseRegistrationToken;
            await firebaseCMService.RegisterToTopic(input.FireBaseRegistrationToken, "CarShareAdd");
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
            if (tablet.Status != TabletStatus.InActive)
            {
                if (!vehicleTablets.Any(t => t.Status != TabletStatus.InActive && t.Id != id))
                {
                    await _vehicleAppService.UpdateVehicleTabletsInfoAsync(
                       new UpdateVehicleTabletsDto()
                       {
                           DriverStatus = DriverStatus.InActive,
                           TabletsCount = vehicleTablets.Count - 1,
                           VehicleId = tablet.VehicleId
                       });
                }
            }

            await base.DeleteAsync(id);
        }

        [Authorize(CarShareAdPermissions.Tablets.Create)]
        public async Task<IEnumerable<InstallationPlacementDto>> GetInstallationPlacementValues()
        {
            var values = Enum.GetValues(typeof(InstallationPlacement)).Cast<InstallationPlacement>();
            var placementDtos = values.Select(v => new InstallationPlacementDto
            {
                Id = (int)v,
                Name = _stringLocalizer.GetString($"Enum:InstallationPlacement.{(int)v}")
            });
            return await Task.FromResult(placementDtos.ToList());
        }
    }
}
