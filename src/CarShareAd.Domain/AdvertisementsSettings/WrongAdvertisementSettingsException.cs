using Volo.Abp;

namespace CarShareAd.AdvertisementsSettings
{
    public class WrongAdvertisementSettingsException : BusinessException
    {
        public WrongAdvertisementSettingsException() : base(CarShareAdDomainErrorCodes.InvalidAdvertisementSettings)
        { }
    }
}
