using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Vehicles
{
    public class WrongVehicleTabletsStatusException : BusinessException
    {
        public WrongVehicleTabletsStatusException(int uniqueNumber, string driverName)
        : base(CarShareAdDomainErrorCodes.WrongVehicleTabletsStatus)
        {
            WithData("uniqueNumber", uniqueNumber);
            WithData("driverName", driverName);
        }
    }
}
