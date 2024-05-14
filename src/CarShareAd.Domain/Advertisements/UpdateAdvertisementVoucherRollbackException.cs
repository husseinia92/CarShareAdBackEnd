using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
