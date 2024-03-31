using CarShareAd.Advertisements;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;

namespace CarShareAd.Advertisers
{
    public class Advertiser : FullAuditedAggregateRoot<Guid>
    {
        public string Name { get; set; }
        public string CommercialNumber { get; set; } 
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string LineOfBusiness { get; set; } 
        public string Address { get; set; }
        [AllowNull]
        public ICollection<IdentityUser>? Users { get; set; }
        public string? LogoFileName { get; set; }
    }
}
