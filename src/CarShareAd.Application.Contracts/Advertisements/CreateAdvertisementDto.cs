using CarShareAd.Enums;
using CarShareAd.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CarShareAd.Advertisements
{
    public class CreateAdvertisementDto : IValidatableObject
    {
        [Required]
        public AdvertisementType AdvertismentType { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [Range(1, 60)]
        public int Duration { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }
        [Required]
        [Range(1, 5000)]
        public decimal Price { get; set; }
        [Required]
        public Guid AdvertiserId { get; set; }
        [Required]
        public bool EnableLeadForm { get; set; } = false;
        [DataType(DataType.EmailAddress)]
        public string? EnableLeadFormEmail { get; set; }
        [Required]
        public IFormFile AdvertisementFile { get; set; }
        public IFormFile? VoucherFile { get; set; }
        [Required]
        public bool EnableVoucher { get; set; } = false;
        public string FileName { get; set; }
        public string? VoucherFileName { get; set; }
        [Required]
        [Range(0,10)]
        public int VideoVolumePerAdvertisement { get; set; }
        [Required]
        public bool EnableExternalResourceURL { get; set; } = false;
        [DataType(DataType.Url)]
        public string? ExternalResourceURL { get; set; }
        [Required]
        public bool IsDemo { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EnableLeadForm == true && string.IsNullOrEmpty(EnableLeadFormEmail))
            {
                yield return new ValidationResult("EnableLeadFormEmail is required when EnableLeadForm is True", new[] { nameof(EnableLeadFormEmail) });
            }
        }
    }
}
