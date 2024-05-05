using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Advertisers
{
    public class AdvertiserHasActiveAdvertisementException : BusinessException
    {
        public AdvertiserHasActiveAdvertisementException(string advertisements)
        : base(CarShareAdDomainErrorCodes.AdvertiserHasActiveAdvertisement)
        {
            WithData("advertisements", advertisements);
        }
    }
}
