using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarShareAd.AdvertisementsSettings
{
    public class AdvertisementSettingMobileDto
    {
        public int? DurationBetweenAdvertisementsInSeconds { get; set; }
        public int? DurationBetweenAdvertisementsSyncInSeconds { get; set; }
        public int? DurationBetweenGeolocationUpdateInSeconds { get; set; }
        public int? DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds { get; set; }
        public int? DurationBetweenBatteryChargePercentageUpdateInSeconds { get; set; }
        public int? DurationBetweenScreenBrightnessPercentageUpdateInSeconds { get; set; }
        public int? DurationBetweenAdvertisementSettingSyncInSeconds { get; set; }
        public int? DefaultDurationUpdateSyncInSeconds { get; set; }
        public int? FirstThresholdBatteryChargePercentageValue { get; set; }
        public int? SecondThresholdBatteryChargePercentageValue { get; set; }
        public int? ThirdThresholdBatteryChargePercentageValue { get; set; }
        public List<string> NewsFeedUrls { get; set; }
        public List<string> WeatherUrls { get; set; }
        public List<string> EntertainmentUrls { get; set; }
        public string? VoucherUrl { get; set; }
        public string? LeadUrl { get; set; }
        public string? ExternalResourceUrl { get; set; }
    }
}
