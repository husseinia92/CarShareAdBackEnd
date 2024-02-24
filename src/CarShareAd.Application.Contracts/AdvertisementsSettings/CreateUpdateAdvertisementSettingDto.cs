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
        [StringLength(1000)]
        public List<string> NewsFeedUrls { get; set; }
        [Required]
        [StringLength(1000)]
        public List<string> WeatherUrls { get; set; }
    }
}
