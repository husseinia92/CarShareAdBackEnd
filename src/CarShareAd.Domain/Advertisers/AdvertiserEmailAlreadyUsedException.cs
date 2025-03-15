using Volo.Abp;

namespace CarShareAd.Advertisers
{
    public class AdvertiserEmailAlreadyUsedException : BusinessException
    {
        public AdvertiserEmailAlreadyUsedException()
         : base(CarShareAdDomainErrorCodes.AdvertiserEmailAlreadyUsed) 
        { }
    }
}
