using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.AdvertisementsSettings
{
    public class AdvertisementSettingDto : AuditedEntityDto<Guid>
    {
        public int? DurationBetweenAdvertisementsInSeconds { get; set; }
        public int? DurationBetweenAdvertisementsSyncInSeconds { get; set; }
        public int? DurationBetweenGeolocationUpdateInSeconds { get; set; }
        public int? DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds { get; set; }
        public int? DurationBetweenBatteryChargePercentageUpdateInSeconds { get; set; }
        public int? DurationBetweenScreenBrightnessPercentageUpdateInSeconds { get; set; }
        public int? DurationBetweenAdvertisementSettingSyncInSeconds { get; set; }
        public int? FirstThresholdBatteryChargePercentageValue { get; set; }
        public int? SecondThresholdBatteryChargePercentageValue { get; set; }
        public int? ThirdThresholdBatteryChargePercentageValue { get; set; }
        public string? NewsFeedUrl1 { get; set; }
        public string? NewsFeedUrl2 { get; set; }
        public string? NewsFeedUrl3 { get; set; }
        public string? WeatherUrl1 { get; set; }
        public string? WeatherUrl2 { get; set; }
        public string? WeatherUrl3 { get; set; }
        public string? EntertainmentUrl1 { get; set; }
        public string? EntertainmentUrl2 { get; set; }
        public string? EntertainmentUrl3 { get; set; }
        public string? ExternalResourceUrl {  get; set; }
    }
}
