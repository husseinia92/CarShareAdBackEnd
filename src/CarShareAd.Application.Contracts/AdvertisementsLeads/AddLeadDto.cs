using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarShareAd.AdvertisementsLeads
{
    public class AddLeadDto
    {
        [StringLength(100)]
        public string LeadName { get; set; }
        [DataType(DataType.EmailAddress)]
        public string LeadEmailAddress { get; set; }
        [DataType(DataType.PhoneNumber)]
        public string LeadPhoneNumber { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
    }
}
