using CarShareAd.Vehicles;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace CarShareAd.Tablets
{
    public interface ITabletAppService : ICrudAppService<
        TabletDto,
        Guid,
        TabletSearchFilterDto,
        UpdateTabletDto>
    {
        Task<List<TabletDto>> GetTabletsByVehicleIdAsync(Guid id);
    }
}
