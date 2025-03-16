using Volo.Abp;

namespace CarShareAd.Advertisements
{
    public class UpdateAdvertisementVoucherRollbackException : BusinessException
    {
        public UpdateAdvertisementVoucherRollbackException()
        : base(CarShareAdDomainErrorCodes.UpdateAdvertisementVoucherRollback)
        { }
    }
}
