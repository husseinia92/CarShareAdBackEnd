using Volo.Abp;

namespace CarShareAd.LockModeFailedTrials
{
    public class UnlockTabletModeIsDisabledException : BusinessException
    {
        public UnlockTabletModeIsDisabledException()
        : base(CarShareAdDomainErrorCodes.UnlockTabletModeIsDisabled)
        { }
    }
}
