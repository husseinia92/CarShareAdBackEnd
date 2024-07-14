using Volo.Abp;

namespace CarShareAd.Vehicles
{
    public class InvalidVehicleIdException : BusinessException
    {
        public InvalidVehicleIdException()
        : base(CarShareAdDomainErrorCodes.InvalidVehicleId)
        { }
    }
}
