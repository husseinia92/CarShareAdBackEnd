using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.AdvertisementCounts
{
    public class AdvertisementCount : FullAuditedAggregateRoot<Guid>
    {
        public Guid VehicleId { get; set; }
        public Guid AdvertisementId { get; set; }
        public DateTime TrackingDate { get; set; }
        public int Count { get; set; }
        public Guid TabletId { get; set; }
    }
}
