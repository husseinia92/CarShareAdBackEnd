using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.AdvertisementsSettings
{
    public class AdvertisementSettingDto : AuditedEntityDto<Guid>
    {
        public int DurationBetweenAdvertisementsInSeconds { get; set; }
        public List<string> NewsFeedUrls { get; set; }
        public List<string> WeatherUrls { get; set; }
    }
}
