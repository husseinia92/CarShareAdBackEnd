using Volo.Abp;

namespace CarShareAd.Vehicles
{
    public class InvalidVehicleStatusException : BusinessException
    {
        public InvalidVehicleStatusException()
        : base(CarShareAdDomainErrorCodes.InvalidVehicleStatus)
        { }
    }
}
