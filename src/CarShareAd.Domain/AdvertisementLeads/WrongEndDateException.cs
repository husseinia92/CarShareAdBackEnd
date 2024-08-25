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
