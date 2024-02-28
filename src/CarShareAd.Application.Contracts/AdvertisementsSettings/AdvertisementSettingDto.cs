using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.AdvertisementsSettings
{
    public class AdvertisementSettingDto : AuditedEntityDto<Guid>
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
        public List<string> NewsFeedUrls { get; set; }
        public List<string> WeatherUrls { get; set; }
    }
}
