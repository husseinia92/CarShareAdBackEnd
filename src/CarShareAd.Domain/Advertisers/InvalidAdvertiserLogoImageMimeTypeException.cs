using Volo.Abp;

namespace CarShareAd.Advertisers
{
    public class InvalidAdvertiserLogoImageMimeTypeException : BusinessException
    {
        public InvalidAdvertiserLogoImageMimeTypeException()
        : base(CarShareAdDomainErrorCodes.InvalidAdvertiserLogoImageMimeType)
        { }
    }
}
