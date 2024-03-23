using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarShareAd.Advertisers
{
    public class CreateUpdateAdvertiserDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string CommercialNumber { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string? LineOfBusiness { get; set; }
        [Required]
        public string? Address { get; set; }
        public IFormFile? Logo { get; set; }
    }
}
