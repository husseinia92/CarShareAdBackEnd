using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        public int DurationBetweenAdvertisementSettingSyncInSeconds { get; set; }
        public int DefaultDurationUpdateSyncInSeconds { get; set; }
        public int FirstThresholdBatteryChargePercentageValue { get; set; }
        public int SecondThresholdBatteryChargePercentageValue { get; set; }
        public int ThirdThresholdBatteryChargePercentageValue { get; set; }
        public string? NewsFeedUrls { get; set; }
        public string? WeatherUrls { get; set; }
        public string? EntertainmentUrls { get; set; }
        public string? VoucherUrl { get; set; }
        public string? LeadUrl { get; set; }
        public string? ExternalResourceUrl { get; set;}
    }
}
