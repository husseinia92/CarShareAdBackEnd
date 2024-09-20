using CarShareAd.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace CarShareAd.Advertisements
{
    public class UpdateAdvertisementDto
    {
        [Required]
        public AdvertisementType AdvertismentType { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }
        [Required]
        public bool EnableLeadForm { get; set; } = false;
        [DataType(DataType.EmailAddress)]
        public string? EnableLeadFormEmail { get; set; }
        [Required]
        public bool EnableVoucher { get; set; } = false;
        public string? VoucherFileName { get; set; }
        public IFormFile? VoucherFile { get; set; }
        [Required]
        [Range(0, 10)]
        public int VideoVolumePerAdvertisement { get; set; }
        [Required]
        public bool EnableExternalResourceURL { get; set; } = false;
        [DataType(DataType.Url)]
        public string? ExternalResourceURL { get; set; }
        [Required]
        [Range(1, 60)]
        public int Duration { get; set; }
        [Required]
        public bool IsDemoAdvertisement { get; set; }
        public bool NotifyEnd { get; set; }
    }
}
