using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.AdvertisementLeads
{
    public class LeadDoesNotBelongsToAdvertiserException : BusinessException
    {
        public LeadDoesNotBelongsToAdvertiserException()
           : base(CarShareAdDomainErrorCodes.LeadDoesNotBelongsToAdvertiser) { }
    }
}
