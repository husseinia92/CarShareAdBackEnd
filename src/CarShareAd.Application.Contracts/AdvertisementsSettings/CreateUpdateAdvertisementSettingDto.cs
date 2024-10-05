using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace CarShareAd.AdvertisementsSettings
{
    public class CreateUpdateAdvertisementSettingDto
    {
        [Required]
        [Range(1, 60)]
        public int DurationBetweenAdvertisementsInSeconds { get; set; }
        [Required]
        [Range(1, 86400)]
        public int DurationBetweenAdvertisementsSyncInSeconds { get; set; }
        [Required]
        [Range(1, 3600)]
        public int DurationBetweenGeolocationUpdateInSeconds { get; set; }
        [Required]
        [Range(1, 3600)]
        public int DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds { get; set; }
        [Required]
        [Range(1, 3600)]
        public int DurationBetweenBatteryChargePercentageUpdateInSeconds { get; set; }
        [Required]
        [Range(1, 3600)]
        public int DurationBetweenScreenBrightnessPercentageUpdateInSeconds { get; set; }
        [Required]
        [Range(1, 2592000)]
        public int DurationBetweenAdvertisementSettingSyncInSeconds { get; set; }
        [Required]
        [Range(1, 2592000)]
        public int DefaultDurationUpdateSyncInSeconds { get; set; }
        [Required]
        [Range(30, 50)]
        public int FirstThresholdBatteryChargePercentageValue { get; set; }
        [Required]
        [Range(15, 29)]
        public int SecondThresholdBatteryChargePercentageValue { get; set; }
        [Required]
        [Range(5, 14)]
        public int ThirdThresholdBatteryChargePercentageValue { get; set; }

        [DataType(DataType.Url)]
        [Required]
        public string? VoucherUrl { get; set; }
        [Required]
        [DataType(DataType.Url)]
        public string? LeadUrl { get; set; }

        [DataType(DataType.Url)]
        public string? NewsFeedUrl1 { get; set; }
        [DataType(DataType.Url)]
        public string? NewsFeedUrl2 { get; set; }
        [DataType(DataType.Url)]
        public string? NewsFeedUrl3 { get; set; }
        [DataType(DataType.Url)]
        public string? WeatherUrl1 { get; set; }
        [DataType(DataType.Url)]
        public string? WeatherUrl2 { get; set; }
        [DataType(DataType.Url)]
        public string? WeatherUrl3 { get; set; }
        [DataType(DataType.Url)]
        public string? EntertainmentUrl1 { get; set; }
        [DataType(DataType.Url)]
        public string? EntertainmentUrl2 { get; set; }
        [DataType(DataType.Url)]
        public string? EntertainmentUrl3 { get; set; }
        [Required]
        [DataType(DataType.Url)]
        public string? ExternalResourceURL { get; set; }
        public IFormFile? DefaultAdvertisementFile { get; set; }

        public bool HasDefaultAdvertisementFile
        {
            get
            {
                return DefaultAdvertisementFile != null && DefaultAdvertisementFile.Length > 0;
            }
        }
    }
}
