using Volo.Abp;

namespace CarShareAd.Advertisers
{
    public class AdvertiserHasActiveAdvertisementException : BusinessException
    {
        public AdvertiserHasActiveAdvertisementException()
        : base(CarShareAdDomainErrorCodes.AdvertiserHasActiveAdvertisement)
        { }
    }
}
