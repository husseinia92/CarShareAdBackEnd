using CarShareAd.Advertisements;
using CarShareAd.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.Tablets
{
    public class Tablet : FullAuditedAggregateRoot<Guid>
    {
        public Guid VehicleId { get; set; }
        public int UniqueNumber { get; set; }
        public string BrandName { get; set; }
        public InstallationPlacement InstallationPlacement { get; set; }
        public DateTime AdvertisementsLastSyncDate { get; set; }
        public TabletStatus Status { get; set; }
        public ICollection<Advertisement> Advertisements { get; set; }
        public string FireBaseRegistrationToken { get; set; }
        public LockModeStatus LockModeStatus { get; set; }
        public DateTime LockUnlockModeDate { get; set; }
        public bool EnableUnlockMode { get; set; }
        public DateTime EnableUnlockModeDate { get; set; }
        public bool IsDemo {  get; set; }
    }
}
