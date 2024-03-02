using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarShareAd.AdvertisementsSettings
{
    public class CreateUpdateAdvertisementSettingDto
    {
        [Required]
        public int DurationBetweenAdvertisementsInSeconds { get; set; }
        [Required]
        public int DurationBetweenAdvertisementsSyncInSeconds { get; set; }
        [Required]
        public int DurationBetweenGeolocationUpdateInSeconds { get; set; }
        [Required]
        public int DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds { get; set; }
        [Required]
        public int DurationBetweenBatteryChargePercentageUpdateInSeconds { get; set; }
        [Required]
        public int DurationBetweenScreenBrightnessPercentageUpdateInSeconds { get; set; }
        [Required]
        public int FirstThresholdBatteryChargePercentageValue { get; set; }
        [Required]
        public int SecondThresholdBatteryChargePercentageValue { get; set; }
        [Required]
        public int ThirdThresholdBatteryChargePercentageValue { get; set; }
        public string? NewsFeedUrl1 { get; set; }
        public string? NewsFeedUrl2 { get; set; }
        public string? NewsFeedUrl3 { get; set; }
        public string? WeatherUrl1 { get; set; }
        public string? WeatherUrl2 { get; set; }
        public string? WeatherUrl3 { get; set; }
    }
}
