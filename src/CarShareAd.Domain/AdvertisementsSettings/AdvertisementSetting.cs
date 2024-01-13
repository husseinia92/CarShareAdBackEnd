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
        public int DurationBetweenAdvertisements { get; set; }
        public List<string> NewsFeedUrls { get; set; }
        public List<string> WeatherUrls { get; set; }
    }
}
