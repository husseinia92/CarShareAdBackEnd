using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Advertisers
{
    public class AdvertiserDto : AuditedEntityDto<Guid>
    {
        public string Name { get; set; }
        public string CommercialNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string LineOfBusiness { get; set; }
        public string Address { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
