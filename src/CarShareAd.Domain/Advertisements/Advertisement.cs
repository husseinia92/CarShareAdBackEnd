using CarShareAd.AdvertisementLeads;
using CarShareAd.Advertisers;
using CarShareAd.Enums;
using CarShareAd.Tablets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.Advertisements
{
    public class Advertisement : FullAuditedAggregateRoot<Guid>
    {
        public AdvertisementType AdvertismentType { get; set; }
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

        [ForeignKey("AdvertiserId")]
        public Advertiser Advertiser { get; set; }

        public ICollection<AdvertisementLead> AdvertisementLeads { get; set; }
        public ICollection<Tablet> Tablets { get; set; }
        public int VoucherScanCount { get; set; }
        public int LeadScanCount { get; set; }
        public int VideoVolumePerAdvertisement { get; set; }
        public bool EnableExternalResourceURL { get; set; }
        public string? ExternalResourceURL { get; set; }
        public int ExternalResourceScanCount { get; set; }
        public bool IsDemo {  get; set; }
        public bool NotifyStart { get; set; }
        public bool NotifyEnd { get; set; }
    }
}
