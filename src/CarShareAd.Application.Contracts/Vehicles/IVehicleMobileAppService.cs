using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.DependencyInjection;

namespace CarShareAd.Vehicles
{
    public interface IVehicleMobileAppService : IApplicationService
    {
        Task UpdateVehicleGeolocation(UpdateVehicleGeolocationDto input);
    }
}
