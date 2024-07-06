using CarShareAd.Enums;
using Volo.Abp;

namespace CarShareAd.Tablets
{
    public class WrongTabletInstallationPlacementException : BusinessException
    {
        public WrongTabletInstallationPlacementException(int uniqueNumber, string installationPlacement) 
            : base(CarShareAdDomainErrorCodes.WrongTabletInstallationPlacement)
        {
            WithData("uniqueNumber", uniqueNumber);
            WithData("installationPlacement", installationPlacement);
        }
    }
}
