using CarShareAd.Advertisements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.AdvertisementLeads
{
    public class AdvertisementLead : FullAuditedAggregateRoot<Guid>
    {
        public Guid AdvertisementId { get; set; }
        public string? LeadName { get; set; }
        public string? EmailAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Notes { get; set; }
        public bool? IsEmailSent { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
    }
}
