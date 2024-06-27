using Volo.Abp;

namespace CarShareAd.VehicleGeolocations
{
    public class InvalidVehicleGeolocationLongitudeException : BusinessException
    {
        public InvalidVehicleGeolocationLongitudeException(string longitude)
        : base(CarShareAdDomainErrorCodes.InvalidVehicleGeolocationLongitude)
        {
            WithData("longitude", longitude);
        }
    }
}
