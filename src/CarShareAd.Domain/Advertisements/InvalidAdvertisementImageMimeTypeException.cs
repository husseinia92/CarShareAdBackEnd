using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Advertisements
{
    public class InvalidAdvertisementImageMimeTypeException : BusinessException
    {
        public InvalidAdvertisementImageMimeTypeException()
        : base(CarShareAdDomainErrorCodes.InvalidAdvertisementImageMimeType)
        { }
    }
}
