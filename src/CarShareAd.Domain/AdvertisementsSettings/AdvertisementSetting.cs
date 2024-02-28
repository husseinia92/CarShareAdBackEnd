using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.AdvertisementsSettings
{
    public class AdvertisementSetting : FullAuditedAggregateRoot<Guid>
    {
        public int DurationBetweenAdvertisementsInSeconds { get; set; }
        public int DurationBetweenAdvertisementsSyncInSeconds {  get; set; }
        public int DurationBetweenGeolocationUpdateInSeconds { get; set; }
        public int DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds { get; set; }
        public int DurationBetweenBatteryChargePercentageUpdateInSeconds { get; set; }
        public int DurationBetweenScreenBrightnessPercentageUpdateInSeconds { get; set; }
        public decimal FirstThresholdBatteryChargePercentageValue { get; set; }
        public decimal SecondThresholdBatteryChargePercentageValue { get; set; }
        public decimal ThirdThresholdBatteryChargePercentageValue { get; set; }
        public List<string> NewsFeedUrls { get; set; }
        public List<string> WeatherUrls { get; set; }
    }
}
