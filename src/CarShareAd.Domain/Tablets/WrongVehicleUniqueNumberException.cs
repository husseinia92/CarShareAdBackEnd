using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Tablets
{
    public class WrongVehicleUniqueNumberException : BusinessException
    {
        public WrongVehicleUniqueNumberException(int uniqueNumber)
        : base(CarShareAdDomainErrorCodes.WrongVehicleUniqueNumber)
        {
            WithData("uniqueNumber", uniqueNumber);
        }
    }
}
