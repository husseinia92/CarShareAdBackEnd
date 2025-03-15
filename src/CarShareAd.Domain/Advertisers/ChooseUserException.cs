using Volo.Abp;

namespace CarShareAd.Advertisers
{
    public class ChooseUserException : BusinessException
    {
        public ChooseUserException()
        : base(CarShareAdDomainErrorCodes.ChooseUser)
        { }
    }
}
