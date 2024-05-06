using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CarShareAd.Vehicles
{
    public interface IVehicleAppService : ICrudAppService<
        VehicleDto,
        Guid,
        VehicleSearchFilterDto,
        CreateVehicleDto, UpdateVehicleDto>
    { 
        Task<VehicleDto> GetVehicleByUniqueNumberAsync(int uniqueNumber);
        Task<VehicleDto> UpdateVehicleTabletsInfoAsync (UpdateVehicleTabletsDto input);
        Task<List<VehicleDto>> GetAllVehiclesAsync();
    }
}
