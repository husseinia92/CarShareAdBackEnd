using AutoMapper.Internal;
using CarShareAd.Permissions;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EventBus;
using Volo.Abp.ObjectMapping;

namespace CarShareAd.Tablets
{
    [Authorize(CarShareAdPermissions.Tablets.Default)]
    public class TabletAppService :
    CrudAppService<
        Tablet,
        TabletDto,
        Guid,
        TabletSearchFilterDto,
        UpdateTabletDto>,
    ITabletAppService
    {
        private readonly IVehicleAppService _vehicleAppService;
        private readonly IStringLocalizer<TabletAppService> _l;

        public TabletAppService(IRepository<Tablet, Guid> repository,
            IVehicleAppService vehicleAppService, IStringLocalizer<TabletAppService> l) : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Tablets.Default;
            GetListPolicyName = CarShareAdPermissions.Tablets.Default;
            UpdatePolicyName = CarShareAdPermissions.Tablets.Edit;
            DeletePolicyName = CarShareAdPermissions.Tablets.Delete;
            _vehicleAppService = vehicleAppService;
            _l = l;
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

        public override async Task<TabletDto> UpdateAsync(Guid id, UpdateTabletDto input)
        {
            var tablet = await Repository.GetAsync(id, true);
            var vehicle = await _vehicleAppService.GetAsync(tablet.VehicleId);
            var test = _l["WrongVehicleUniqueNumber"];
            if (vehicle != null)
            {
                if (vehicle.UniqueNumber != input.VehicleUniqueNumber)
                {
                    var newVehicle = await _vehicleAppService
                        .GetByUniqueNumberAsync(input.VehicleUniqueNumber);
                    if (newVehicle == null)
                        throw new UserFriendlyException(
                            _l["WrongVehicleUniqueNumber"]);
                    tablet.VehicleId = newVehicle.Id;
                }
            }

            tablet.BrandName = input.BrandName;
            tablet.InstallationPlacement = input.InstallationPlacement;
            tablet.Status = input.Status;
            await Repository.UpdateAsync(tablet, true);
            return ObjectMapper.Map<Tablet, TabletDto>(tablet);
        }
    }
}
