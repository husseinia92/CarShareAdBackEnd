using System;
using CarShareAd.Advertisers;
using CarShareAd.Enums;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Advertisements
{
    public class AdvertisementDto : AuditedEntityDto<Guid>
    {
        public AdvertisementType AdvertismentType { get; set; }
        public string AdvertiserName { get; set; }
        public string AdvertiserEmail { get; set; }
        public string AdvertiserPhoneNumber { get; set; }
        public AdvertiserDto Advertiser { get; set; }
        public int Duration { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public bool EnableLeadForm { get; set; }
        public string? EnableLeadFormEmail { get; set; }
        public bool EnableVoucher { get; set; }
        public string Name { get; set; }
        public string VoucherFileName { get; set; }
        public int VideoVolumePerAdvertisement { get; set; }
        public DateTime CreationTime { get; set; }
        public AdvertisementStatus AdvertisementStatus { get; set; }
        public bool EnableExternalResourceURL { get; set; } = false;
        public string? ExternalResourceURL { get; set; }
        public bool IsDemo { get; set; }
    }
}
