using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarShareAd.AdvertisementsLeads
{
    public class CreateUpdateAdvertisementLeadDto
    {
        [Required]
        public Guid AdvertisementId { get; set; }
        [StringLength(100)]
        public string LeadName { get; set; }
        [Required(ErrorMessage = "AdvertisementLead_EitherPhoneNumberOrEmailIsRequired")]
        [RegularExpression(@"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$",
            ErrorMessage = "AdvertisementLead_InvalidEmailAddress")]
        public string EmailAddress { get; set; }
        [Required(ErrorMessage = "AdvertisementLead_EitherPhoneNumberOrEmailIsRequired")]
        [RegularExpression(@"^[0-9\s]*$", ErrorMessage = "AdvertisementLead_InvalidPhoneNumber")]
        public string PhoneNumber { get; set; }
        public string? Notes { get; set; }
    }
}
