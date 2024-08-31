using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarShareAd.Tablets
{
    public interface ITabletSharedAppService
    {
        Task<List<TabletDto>> GetTabletsByVehicleIdAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}
