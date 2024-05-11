using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Advertisements
{
    public class InvalidAdvertisementDatesException : BusinessException
    {
        public InvalidAdvertisementDatesException(DateTime endDate, DateTime currentDate)
        : base(CarShareAdDomainErrorCodes.InvalidAdvertisementDates)
        {
            WithData("endDate", endDate);
            WithData("currentDate", currentDate);
        }
    }
}
