using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarShareAd.Enums;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.TabletsHealth
{
    public class TabletHealth : FullAuditedAggregateRoot<Guid>
    {
        public Guid TabletId { get; set; }
        public HealthType Type { get; set; }
        public string Value { get; set; }
    }
}
