using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.LockModeFailedTrials
{
    public class LockModeFailedTrial : FullAuditedAggregateRoot<Guid>
    {
        public Guid TabletId { get; set; }
    }
}
