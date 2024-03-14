using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.AdvertisementLeads
{
    public class WrongEndDateException : BusinessException
    {
        public WrongEndDateException()
        : base(CarShareAdDomainErrorCodes.EndDateMustBeGreaterThanStartDate)
        {
        }
    }
}
