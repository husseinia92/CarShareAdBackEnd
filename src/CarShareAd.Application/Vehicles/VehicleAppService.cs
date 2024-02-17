using CarShareAd.Enums;
using CarShareAd.Permissions;
using CarShareAd.Tablets;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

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
        public VehicleAppService(IRepository<Vehicle, Guid> repository)
            : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Vehicles.Default;
            GetListPolicyName = CarShareAdPermissions.Vehicles.Default;
            CreatePolicyName = CarShareAdPermissions.Vehicles.Create;
            UpdatePolicyName = CarShareAdPermissions.Vehicles.Edit;
            DeletePolicyName = CarShareAdPermissions.Vehicles.Delete;
        }

        public override async Task<PagedResultDto<VehicleDto>> GetListAsync(VehicleSearchFilterDto input)
        {
            int.TryParse(input.Filter, out int filter);
            var queryable = await base.Repository.GetQueryableAsync();
            var query = queryable
           .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
           vehicle => vehicle.DriverName.ToLower().Contains(input.Filter.Trim().ToLower())
           || vehicle.DriverPhoneNumber.ToLower().Contains(input.Filter.Trim().ToLower())
           || vehicle.UniqueNumber == filter)
           .OrderBy(vehicle => input.Sorting ?? nameof(Vehicle.UniqueNumber).ToLower())
           .PageBy(input);

            var count = await AsyncExecuter
                .CountAsync(string.IsNullOrWhiteSpace(input.Filter) ? queryable : query);
            var vehicles = await AsyncExecuter.ToListAsync(query);

            var result = ObjectMapper.Map<List<Vehicle>, List<VehicleDto>>(vehicles);

            return new PagedResultDto<VehicleDto> { Items = result, TotalCount = count };
        }

        public override async Task<VehicleDto> CreateAsync(CreateUpdateVehicleDto input)
        {
            int nextUniqueNumber = 1;
            var queryable = await base.Repository.GetQueryableAsync();
            var query = queryable.OrderByDescending(vehicle => vehicle.UniqueNumber);
            var recentVehicle = await AsyncExecuter.FirstAsync(query);
            if (recentVehicle != null)
                nextUniqueNumber = recentVehicle.UniqueNumber + 1;

            var vehicle = ObjectMapper.Map<CreateUpdateVehicleDto, Vehicle>(input);
            vehicle.CreationTime = DateTime.Now;
            vehicle.Status = DriverStatus.Active;
            vehicle.UniqueNumber = nextUniqueNumber;
            await Repository.InsertAsync(vehicle);
            return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
        }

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

        public override async Task DeleteAsync(Guid id)
        {
            var vehicle = await Repository.GetAsync(id);
            vehicle.WorkingEndDate = DateTime.Now;
            await Repository.UpdateAsync(vehicle, true);
            await base.DeleteAsync(id);
            return;
        }

        public async Task<VehicleDto> GetByUniqueNumberAsync(int uniqueNumber)
        {
            var vehicle = await Repository
                .FirstOrDefaultAsync(e => e.UniqueNumber == uniqueNumber && !e.IsDeleted);
            return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
        }

        public async Task<VehicleDto> UpdateVehicleTabletsInfoAsync(Guid vehicleId, UpdateVehicleTabletsDto input)
        {
            var vehicle = await Repository.GetAsync(vehicleId);
            vehicle.TabletsCount = input.TabletsCount;
            vehicle.Status = input.DriverStatus;
            if (input.DriverStatus == DriverStatus.InActive) 
                vehicle.WorkingEndDate = DateTime.Now;
            await Repository.UpdateAsync(vehicle, true);
            return ObjectMapper.Map<Vehicle, VehicleDto>(vehicle);
        }
    }
}
