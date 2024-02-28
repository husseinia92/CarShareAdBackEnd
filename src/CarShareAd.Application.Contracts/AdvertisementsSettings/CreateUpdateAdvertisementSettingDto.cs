using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarShareAd.AdvertisementsSettings
{
    public class CreateUpdateAdvertisementSettingDto
    {
        public int DurationBetweenAdvertisementsInSeconds { get; set; }
        public int DurationBetweenAdvertisementsSyncInSeconds { get; set; }
        public int DurationBetweenGeolocationUpdateInSeconds { get; set; }
        public int DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds { get; set; }
        public int DurationBetweenBatteryChargePercentageUpdateInSeconds { get; set; }
        public int DurationBetweenScreenBrightnessPercentageUpdateInSeconds { get; set; }
        public decimal FirstThresholdBatteryChargePercentageValue { get; set; }
        public decimal SecondThresholdBatteryChargePercentageValue { get; set; }
        public decimal ThirdThresholdBatteryChargePercentageValue { get; set; }
        public string NewsFeedUrl1 { get; set; }
        public string NewsFeedUrl2 { get; set; }
        public string NewsFeedUrl3 { get; set; }
        public string WeatherUrl1 { get; set; }
        public string WeatherUrl2 { get; set; }
        public string WeatherUrl3 { get; set; }
        //[Required]
        //[StringLength(1000)]
        //public List<string> NewsFeedUrls { get; set; }
        //[Required]
        //[StringLength(1000)]
        //public List<string> WeatherUrls { get; set; }
    }
}
