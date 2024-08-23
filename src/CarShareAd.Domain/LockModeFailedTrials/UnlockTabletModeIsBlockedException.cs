using Volo.Abp;

namespace CarShareAd.LockModeFailedTrials
{
    public class UnlockTabletModeIsBlockedException : BusinessException
    {
        public UnlockTabletModeIsBlockedException()
        : base(CarShareAdDomainErrorCodes.UnlockTabletModeIsBlocked)
        { }
    }
}
