using Volo.Abp;

namespace CarShareAd.Advertisements
{
    public class ChooseAdvertisementDurationException : BusinessException
    {
        public ChooseAdvertisementDurationException()
        : base(CarShareAdDomainErrorCodes.ChooseAdvertisementDuration)
        { }
    }
}
