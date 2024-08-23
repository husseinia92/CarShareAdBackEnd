using CarShareAd.Advertisements;
using CarShareAd.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.ScanCounts
{
    public class ScanCount : FullAuditedAggregateRoot<Guid>
    {
        public DateTime Date { get; set; }
        public Guid AdvertisementId { get; set; }
        [ForeignKey("AdvertisementId")]
        public Advertisement Advertisement { get; set; }
        public ScanType ScanType { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
    }
}
