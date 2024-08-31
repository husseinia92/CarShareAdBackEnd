using Volo.Abp;

namespace CarShareAd.Tablets
{
    public class InvalidTabletIdException : BusinessException
    {
        public InvalidTabletIdException()
            : base(CarShareAdDomainErrorCodes.InvalidTabletId)
        { }
    }
}
