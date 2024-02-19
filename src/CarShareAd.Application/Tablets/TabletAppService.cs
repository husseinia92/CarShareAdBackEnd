using AutoMapper.Internal;
using CarShareAd.Enums;
using CarShareAd.Permissions;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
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
        CreateUpdateTabletDto>,
    ITabletAppService
    {
        private readonly IVehicleAppService _vehicleAppService;
        private readonly IStringLocalizer<TabletAppService> _l;
        IRepository<Vehicle, Guid> _vehicleRepository;
        public TabletAppService(IRepository<Tablet, Guid> repository,
            IVehicleAppService vehicleAppService, IStringLocalizer<TabletAppService> l, IRepository<Vehicle, Guid> vehicleRepository) : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Tablets.Default;
            GetListPolicyName = CarShareAdPermissions.Tablets.Default;
            UpdatePolicyName = CarShareAdPermissions.Tablets.Edit;
            DeletePolicyName = CarShareAdPermissions.Tablets.Delete;
            _vehicleAppService = vehicleAppService;
            _l = l;
            this._vehicleRepository = vehicleRepository;
        }

        public override async Task<PagedResultDto<TabletDto>> GetListAsync(TabletSearchFilterDto input)
        {
            PagedResultDto<VehicleDto> vehiclesDto = new PagedResultDto<VehicleDto>();
            PagedResultDto<TabletDto> tabletsDto = new PagedResultDto<TabletDto>();
            List<TabletDto> allTabletsDto = new List<TabletDto>();
            int.TryParse(input.Filter, out int filter);

            var allTablets = await Repository.GetListAsync();
            allTabletsDto = ObjectMapper.Map<List<Tablet>, List<TabletDto>>(allTablets);
            var queryable = await base.Repository.GetQueryableAsync();
            var query = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
            tablet => tablet.UniqueNumber == filter)
           .OrderBy(tablet => input.Sorting ?? nameof(Tablet.UniqueNumber).ToLower())
            .PageBy(input);

            var count = await AsyncExecuter
                .CountAsync(string.IsNullOrWhiteSpace(input.Filter) ? queryable : query);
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
            List<TabletDto> tabletDtos = new List<TabletDto>();

            if (input != null && !string.IsNullOrWhiteSpace(input.Filter))
            {
                var vehicleSearchFilterDto = ObjectMapper
                .Map<TabletSearchFilterDto, VehicleSearchFilterDto>(input);
                vehiclesDto = await _vehicleAppService.GetListAsync(vehicleSearchFilterDto);
                foreach (var vehicleDto in vehiclesDto.Items)
                {
                    var vehicle = await _vehicleAppService
                        .GetByUniqueNumberAsync(vehicleDto.UniqueNumber);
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

            return tabletsDto;
        }

        public override async Task<TabletDto> GetAsync(Guid id)
        {
            var tablet = await Repository.GetAsync(id, true);
            var vehicle = await _vehicleAppService.GetAsync(tablet.VehicleId);
            var tabletDto = ObjectMapper.Map<Tablet, TabletDto>(tablet);
            tabletDto.VehicleUniqueNumber = vehicle.UniqueNumber;
            return tabletDto;
        }
        [Authorize(CarShareAdPermissions.Tablets.Create)]
        public override async Task<TabletDto> CreateAsync(CreateUpdateTabletDto input)
        {

            var vehicle = await _vehicleRepository
            .FirstOrDefaultAsync(e => e.UniqueNumber == input.VehicleUniqueNumber && !e.IsDeleted)
                   ?? throw new WrongVehicleUniqueNumberException(input.VehicleUniqueNumber);

            vehicle.TabletsCount = vehicle.TabletsCount + 1;

            var tablet = await Repository.InsertAsync(new Tablet()
            {
                AdvertisementsLastSyncDate = DateTime.Now,
                BrandName = input.BrandName,
                InstallationPlacement = input.InstallationPlacement,
                Status = input.Status,
                VehicleId = vehicle.Id
            });
            return ObjectMapper.Map<Tablet, TabletDto>(tablet);
        }
        public override async Task<TabletDto> UpdateAsync(Guid id, CreateUpdateTabletDto input)
        {
            var tablet = await Repository.GetAsync(id, true);
            var currentVehicle = await _vehicleAppService.GetAsync(tablet.VehicleId);
            Guid oldVehicleId = Guid.Empty;
            Guid newVehicleId = Guid.Empty;
            int oldUniqueNumber = tablet.UniqueNumber;

            if (currentVehicle != null)
            {
                if (currentVehicle.UniqueNumber != input.VehicleUniqueNumber)
                {
                    var newVehicle = await _vehicleAppService
                        .GetByUniqueNumberAsync(input.VehicleUniqueNumber)
                        ?? throw new WrongVehicleUniqueNumberException(input.VehicleUniqueNumber);
                    if (input.Status != TabletStatus.Active) throw new WrongTabletStatusException();

                    oldVehicleId = tablet.VehicleId;
                    newVehicleId = newVehicle.Id;
                    // Increase tablets count for the new vehicle if the new status is active
                    var updatedNewVehicleInfo = new UpdateVehicleTabletsDto()
                    {
                        DriverStatus = newVehicle.Status,
                        TabletsCount = newVehicle.TabletsCount + 1,
                    };
                    await _vehicleAppService.UpdateVehicleTabletsInfoAsync(newVehicleId,
                        updatedNewVehicleInfo);
                }

                tablet.VehicleId = newVehicleId == Guid.Empty ? tablet.VehicleId : newVehicleId;
                tablet.BrandName = input.BrandName;
                tablet.InstallationPlacement = input.InstallationPlacement;
                tablet.Status = input.Status;
                // Reduce tablets count for the current vehicle if the new status is inactive
                if (input.Status == TabletStatus.InActive)
                    currentVehicle.TabletsCount--;
                // Check if the tablet is the last active one associated with the current vehicle,
                // If it's the case, mark driver status as inactive
                // And set working hours end inside the update
                var vehicleTablets = await GetTabletsByVehicleIdAsync(oldVehicleId);
                if (!vehicleTablets.Any(e => e.Status == TabletStatus.Active
                    && e.UniqueNumber != oldUniqueNumber))
                    currentVehicle.Status = DriverStatus.InActive;
                var updatedCurrentVehicleInfo = new UpdateVehicleTabletsDto()
                {
                    DriverStatus = currentVehicle.Status,
                    TabletsCount = currentVehicle.TabletsCount,
                };
                await _vehicleAppService.UpdateVehicleTabletsInfoAsync(oldVehicleId,
                    updatedCurrentVehicleInfo);
            }

            await Repository.UpdateAsync(tablet, true);
            return ObjectMapper.Map<Tablet, TabletDto>(tablet);
        }

        public async Task<List<TabletDto>> GetTabletsByVehicleIdAsync(Guid id)
        {
            var tablets = await Repository.GetListAsync(e => e.VehicleId == id && !e.IsDeleted);
            return ObjectMapper.Map<List<Tablet>, List<TabletDto>>(tablets);
        }
    }
}
