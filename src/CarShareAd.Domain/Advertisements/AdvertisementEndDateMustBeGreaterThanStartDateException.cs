using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Advertisements
{
    public class AdvertisementEndDateMustBeGreaterThanStartDateException : BusinessException
    {
        public AdvertisementEndDateMustBeGreaterThanStartDateException()
        : base(CarShareAdDomainErrorCodes.AdvertisementEndDateMustBeGreaterThanStartDate)
        { }
    }
}
