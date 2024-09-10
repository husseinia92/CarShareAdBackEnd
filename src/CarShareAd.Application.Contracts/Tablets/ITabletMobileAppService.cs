using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarShareAd.Tablets
{
    public interface ITabletMobileAppService
    {
        Task<TabletMobileDto> CreateAsync(CreateTabletDto input);
        Task<IEnumerable<InstallationPlacementDto>> GetInstallationPlacementValues();
        Task<bool> UpdateRegistrationToken(UpdateRegistrationTokenDto input);
        Task DeleteAsync(Guid id);
    }
}
