using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CarShareAd.Vehicles
{
    public interface IVehicleAppService : ICrudAppService<
        VehicleDto,
        Guid,
        VehicleSearchFilterDto,
        CreateUpdateVehicleDto>
    { }
}
