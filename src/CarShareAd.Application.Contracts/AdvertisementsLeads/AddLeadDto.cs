using System;
using System.Collections.Generic;
using System.Text;

namespace CarShareAd.AdvertisementsLeads
{
    public class AddLeadDto
    {
        public string LeadName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string Notes { get; set; }
    }
}
