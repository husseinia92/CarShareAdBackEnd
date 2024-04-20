using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarShareAd.AdvertisementsLeads
{
    public class LeadContactUsDto 
    {
        public Guid Id { get; set; }
        [MaxLength(100)]
        public string? Name { get; set; }
        public string ContactType { get; set; }
        [MaxLength(250)]
        public string? Email { get; set; }
        [MaxLength(20)]
        public string? Phone { get; set; }
        public string? Notes { get; set; }
    }
}
