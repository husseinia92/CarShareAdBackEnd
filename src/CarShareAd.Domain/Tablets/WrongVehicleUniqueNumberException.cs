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
