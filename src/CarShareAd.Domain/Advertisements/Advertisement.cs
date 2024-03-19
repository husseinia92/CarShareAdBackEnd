using CarShareAd.AdvertisementLeads;
using CarShareAd.Enums;
using CarShareAd.Tablets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.Advertisements
{
    public class Advertisement : FullAuditedAggregateRoot<Guid>
    {
        public AdvertismentType AdvertismentType { get; set; }
        public int Duration { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public Guid AdvertiserId { get; set; }
        public bool EnableLeadForm { get; set; }
        public string? EnableLeadFormEmail { get; set; }
        public bool EnableVoucher { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public string? VoucherFileName { get; set; }
        public ICollection<AdvertisementLead> AdvertisementLeads { get; set; }
        public ICollection<Tablet> Tablets { get; set; }
        public int VoucherScanCount { get; set; }
    }
}
