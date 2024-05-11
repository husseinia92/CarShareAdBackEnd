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
        public AdvertisementType AdvertismentType { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Duration { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        [Required]
        [Range(1, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        public Guid AdvertiserId { get; set; }

        [Required]
        public bool EnableLeadForm { get; set; } = false;

        public string? EnableLeadFormEmail { get; set; }

        [Required]
        public IFormFile AdvertisementFile { get; set; }

        public IFormFile? VoucherFile { get; set; }

        [Required]
        public bool EnableVoucher { get; set; } = false;
        public string FileName { get; set; }
        public string? VoucherFileName { get; set; }
        public int? VideoVolumePerAdvertisement { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EnableLeadForm == true && string.IsNullOrEmpty(EnableLeadFormEmail))
            {
                yield return new ValidationResult("EnableLeadFormEmail is required when EnableLeadForm is True", new[] { nameof(EnableLeadFormEmail) });
            }
        }
    }
}
