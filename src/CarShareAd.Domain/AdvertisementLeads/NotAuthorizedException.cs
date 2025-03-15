using Volo.Abp;

namespace CarShareAd.AdvertisementLeads
{
    public class NotAuthorizedException : BusinessException
    {
        public NotAuthorizedException()
            : base(CarShareAdDomainErrorCodes.NotAuthorized) { }
    }
}
