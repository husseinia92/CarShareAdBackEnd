using CarShareAd.Enums;
using System;

namespace CarShareAd.Advertisements
{
    public class AdvertisementMobileDto
    {
        public Guid Id { get; set; }
        public AdvertisementType AdvertismentType { get; set; }
        public int Duration { get; set; }
        public bool EnableLeadForm { get; set; }
        public bool EnableVoucher { get; set; }
        public bool EnableExternalResourceURL { get; set; } = false;
        public string Name { get; set; }
        public int VideoVolumePerAdvertisement { get; set; }
    }
}
