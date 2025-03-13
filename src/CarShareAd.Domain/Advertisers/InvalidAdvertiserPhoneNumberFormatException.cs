using Volo.Abp;

namespace CarShareAd.Advertisers
{
    public class InvalidAdvertiserPhoneNumberFormatException : BusinessException
    {
        public InvalidAdvertiserPhoneNumberFormatException()
            : base(CarShareAdDomainErrorCodes.InvalidAdvertiserPhoneNumberFormat)
        { }
    }
}
