using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.AdvertisementsLeads
{
    public class AdvertisementLeadDto : AuditedEntityDto<Guid>
    {
        public string AdvertisementName { get; set; }
        public string LeadName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime LeadAdditionTime { get; set; }
        public string? Notes { get; set; }
    }
}
