using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.AdvertisementsSettings
{
    public class InvalidURLException : BusinessException
    {
        public InvalidURLException(string url)
        : base(CarShareAdDomainErrorCodes.InvalidURL)
        {
            WithData("url", url);
        }
    }
}
