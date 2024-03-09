using System;
using System.Collections.Generic;
using System.Text;

namespace CarShareAd.AdvertisementCounts
{
    public class UpdateAdvertisementCountDto
    {
        public Guid TabletId { get; set; }
        public Guid AdvertisementId { get; set; }
        public int Count { get; set; }
    }
}
