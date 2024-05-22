using Volo.Abp;

namespace CarShareAd.Tablets
{
    public class WrongTabletInstallationPlacementException : BusinessException
    {
        public WrongTabletInstallationPlacementException() : base(CarShareAdDomainErrorCodes.WrongTabletInstallationPlacement)
        { }
    }
}
