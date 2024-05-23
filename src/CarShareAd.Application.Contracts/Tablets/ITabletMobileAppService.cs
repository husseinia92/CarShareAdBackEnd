using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarShareAd.Tablets
{
    public interface ITabletMobileAppService
    {
        Task<TabletDto> CreateAsync(CreateTabletDto input);
        Task<IEnumerable<InstallationPlacementDto>> GetInstallationPlacementValues();
        Task UpdateRegistrationToken(UpdateRegistrationTokenDto input);
    }
}
