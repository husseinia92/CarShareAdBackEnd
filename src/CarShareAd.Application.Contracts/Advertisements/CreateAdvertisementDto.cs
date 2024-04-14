using CarShareAd.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CarShareAd.Advertisements
{
    public class CreateAdvertisementDto : IValidatableObject
    {
        [Required]
        public AdvertismentType AdvertismentType { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int Duration { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [DisplayName("{StartDate}")]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [DisplayName("{EndDate}")]
        public DateTime EndDate { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        [DisplayName("{AdvertiserName}")]
        public Guid AdvertiserId { get; set; }

        [Required]
        public bool EnableLeadForm { get; set; } = false;

        public string? EnableLeadFormEmail { get; set; }

        [Required]
        [Display(Name = "{AdvertisementFile}")]
        public IFormFile AdvertisementFile { get; set; }

        [Display(Name = "{VoucherFile}")]
        public IFormFile? VoucherFile { get; set; }

        [Required]
        public bool EnableVoucher { get; set; } = false;
        public string FileName { get; set; }
        public string? VoucherFileName { get; set; }
        [Required]
        public int VideoVolumePerAdvertisement { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EnableLeadForm == true && string.IsNullOrEmpty(EnableLeadFormEmail))
            {
                yield return new ValidationResult("EnableLeadFormEmail is required when EnableLeadForm is True", new[] { nameof(EnableLeadFormEmail) });
            }
        }
    }

}
