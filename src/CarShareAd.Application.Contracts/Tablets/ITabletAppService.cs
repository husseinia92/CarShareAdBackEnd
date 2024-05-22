using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace CarShareAd.Tablets
{
    public interface ITabletAppService : ICrudAppService<
        TabletDto,
        Guid,
        TabletSearchFilterDto,
        CreateTabletDto, UpdateTabletDto>
    {
        Task<List<TabletDto>> GetTabletsByVehicleIdAsync(Guid id);
        Task UpdateRegistrationToken(UpdateRegistrationTokenDto input);
        Task<IEnumerable<InstallationPlacementDto>> GetInstallationPlacementValues();
    }
}
