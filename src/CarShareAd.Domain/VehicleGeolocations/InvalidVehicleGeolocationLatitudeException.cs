using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.VehicleGeolocations
{
    public class InvalidVehicleGeolocationLatitudeException : BusinessException
    {
        public InvalidVehicleGeolocationLatitudeException(string latitude)
        : base(CarShareAdDomainErrorCodes.InvalidVehicleGeolocationLatitude)
        {
            WithData("latitude", latitude);
        }
    }
}
