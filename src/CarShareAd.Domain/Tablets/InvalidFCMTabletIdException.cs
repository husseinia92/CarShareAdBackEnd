using Volo.Abp;

namespace CarShareAd.Tablets
{
    public class InvalidFCMTabletIdException : BusinessException
    {
        public InvalidFCMTabletIdException()
            : base(CarShareAdDomainErrorCodes.InvalidFCMTabletId)
        { }
}
}
