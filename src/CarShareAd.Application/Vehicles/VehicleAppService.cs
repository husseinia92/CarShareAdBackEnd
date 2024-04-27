using CarShareAd.Enums;
using CarShareAd.Permissions;
using CarShareAd.Tablets;
using CarShareAd.Utilities;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Uow;

namespace CarShareAd.Vehicles
{
    [Authorize(CarShareAdPermissions.Vehicles.Default)]
    public class VehicleAppService :
    CrudAppService<
        Vehicle,
        VehicleDto,
        Guid,
        VehicleSearchFilterDto,
        CreateUpdateVehicleDto>,
    IVehicleAppService
    {
        private readonly IRepository<Tablet, Guid> _tabletRepository;

        public VehicleAppService(IRepository<Vehicle, Guid> repository,
            IRepository<Tablet, Guid> tabletRepository) : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Vehicles.Default;
            GetListPolicyName = CarShareAdPermissions.Vehicles.Default;
            CreatePolicyName = CarShareAdPermissions.Vehicles.Create;
            UpdatePolicyName = CarShareAdPermissions.Vehicles.Edit;
            DeletePolicyName = CarShareAdPermissions.Vehicles.Delete;
            _tabletRepository = tabletRepository;
        }

        [Authorize(CarShareAdPermissions.Vehicles.Default)]
        public override async Task<PagedResultDto<VehicleDto>> GetListAsync(VehicleSearchFilterDto input)
        {
            int.TryParse(input.Filter, out int filter);
            var queryable = await base.Repository.GetQueryableAsync();
            var query = queryable
           .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
           vehicle => vehicle.DriverName.ToLower().Contains(input.Filter!.Trim().ToLower())
           || vehicle.DriverPhoneNumber.ToLower().Contains(input.Filter.Trim().ToLower())
           || vehicle.UniqueNumber == filter)
           .OrderBy(vehicle => input.Sorting ?? nameof(Vehicle.UniqueNumber).ToLower())
           .PageBy(input);

            var count = await AsyncExecuter
                .CountAsync(string.IsNullOrWhiteSpace(input.Filter) ? queryable : query);
            var vehicles = await AsyncExecuter.ToListAsync(query);
            var result = ObjectMapper.Map<List<Vehicle>, List<VehicleDto>>(vehicles);
            var vehiclesDto = new PagedResultDto<VehicleDto> { Items = result, TotalCount = count };
            List<VehicleDto> orderedVehicles = [];
            GeneralUtility utility = new();
            orderedVehicles = await utility.OrderListAsync(vehiclesDto, input.Sorting);
            vehiclesDto.Items = orderedVehicles;

            return vehiclesDto;
        }

        [Authorize(CarShareAdPermissions.Vehicles.Create)]
        public override async Task<VehicleDto> CreateAsync(CreateUpdateVehicleDto input)
        {
            //int nextUniqueNumber = 1;
            //var queryable = await base.Repository.GetQueryableAsync();
            //var query = queryable.OrderByDescending(vehicle => vehicle.UniqueNumber);
            //var recentVehicle = await AsyncExecuter.FirstAsync(query);
            //if (recentVehicle != null)
            //    nextUniqueNumber = recentVehicle.UniqueNumber + 1;

            var vehicle = ObjectMapper.Map<CreateUpdateVehicleDto, Vehicle>(input);
            vehicle.CreationTime = DateTime.Now;
            vehicle.Status = DriverStatus.Active;
            //vehicle.UniqueNumber = nextUniqueNumber;
            await Repository.InsertAsync(vehicle);
            return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
        }

        [Authorize(CarShareAdPermissions.Vehicles.Edit)]
        public override async Task<VehicleDto> UpdateAsync(Guid id, CreateUpdateVehicleDto input)
        {
            var vehicle = await Repository.GetAsync(id);
            vehicle.DriverName = input.DriverName;
            vehicle.DriverPhoneNumber = input.DriverPhoneNumber;
            vehicle.AvgDailyWorkingHours = input.AvgDailyWorkingHours;
            vehicle.DriverAddress = input.DriverAddress;
            vehicle.WorkingStartDate = input.WorkingStartDate;
            vehicle.DriverAppName = input.DriverAppName;
            vehicle.DriverAppRating = input.DriverAppRating;
            vehicle.PlateNumber = input.PlateNumber;
            vehicle.DriverAppUserName = input.DriverAppUserName;
            vehicle.Status = input.Status;
            if (input.Status == DriverStatus.InActive)
                vehicle.WorkingEndDate = DateTime.Now;

            await Repository.UpdateAsync(vehicle, true);
            return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
        }

        [Authorize(CarShareAdPermissions.Vehicles.Delete)]
        public override async Task DeleteAsync(Guid id)
        {
            var vehicle = await Repository.GetAsync(id, true);
            var tablets = await _tabletRepository.GetListAsync(e => e.VehicleId == id, true);
            if (tablets.Any(t => t.Status != TabletStatus.InActive))
            {
                throw new WrongVehicleTabletsStatusException(vehicle.UniqueNumber,
                    vehicle.DriverName);
            }

            vehicle.WorkingEndDate = DateTime.Now;
            await Repository.UpdateAsync(vehicle, true);
            await base.DeleteAsync(id);
        }

        [Authorize(CarShareAdPermissions.Vehicles.Default)]
        public async Task<VehicleDto> GetVehicleByUniqueNumberAsync(int uniqueNumber)
        {
            var vehicle = await Repository
                .FirstOrDefaultAsync(e => e.UniqueNumber == uniqueNumber && !e.IsDeleted);
            return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
        }

        [Authorize(CarShareAdPermissions.Vehicles.Edit)]
        public async Task<VehicleDto> UpdateVehicleTabletsInfoAsync(UpdateVehicleTabletsDto input)
        {
            var vehicle = await Repository.GetAsync(input.VehicleId, true);
            vehicle.Status = input.DriverStatus;
            vehicle.TabletsCount = input.TabletsCount;
            if (input.DriverStatus == DriverStatus.InActive) 
            {
                vehicle.WorkingEndDate = DateTime.Now;
            }
            else
            {
                vehicle.WorkingEndDate = DateTime.MinValue;
            }
            if (input.IsNewVehicle) 
            {
                var tablet = await _tabletRepository.GetAsync(input.TabletId, true);
                tablet.VehicleId = input.VehicleId;
                await _tabletRepository.UpdateAsync(tablet, true);
            }
            var updated = await Repository.UpdateAsync(vehicle, true);
            return ObjectMapper.Map<Vehicle, VehicleDto>(updated);
        }

        public async Task<List<VehicleDto>> GetAllVehiclesAsync()
        {
            var queryable = await Repository.GetQueryableAsync();
            var vehicles = await AsyncExecuter.ToListAsync(queryable);
            return ObjectMapper.Map<List<Vehicle>, List<VehicleDto>>(vehicles);
        }
    }
}
