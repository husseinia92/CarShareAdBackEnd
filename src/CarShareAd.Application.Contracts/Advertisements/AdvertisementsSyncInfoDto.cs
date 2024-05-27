using CarShareAd.Enums;

namespace CarShareAd.Advertisements
{
    public class AdvertisementsSyncInfoDto
    {
        public AdvertisementsSyncStatus AdvertisementsSyncStatus { get; set; }
        public string HoursSinceLastAdvertisementsSync {  get; set; }
    }
}
