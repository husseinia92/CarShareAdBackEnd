using CarShareAd.Enums;
using System;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.Tablets
{
    public class TabletDto : AuditedEntityDto<Guid>
    {
        public string DriverName { get; set; }
        public string DriverPhoneNumber { get; set; }
        public int VehicleUniqueNumber { get; set; }
        public int UniqueNumber { get; set; }
        public string BrandName { get; set; }
        public DateTime CreationTime { get; set; }
        public InstallationPlacement InstallationPlacement { get; set; }
        public DateTime AdvertisementsLastSyncDate { get; set; }
        public TabletStatus Status { get; set; }
        public Guid VehicleId { get; set; }
        public AdvertisementsSyncStatus AdvertisementsSyncStatus { get; set; }
        public string HoursSinceLastAdvertisementsSync {  get; set; }
        public LockModeStatus LockModeStatus { get; set; }
        public DateTime LockUnlockModeDate { get; set; }
        public bool EnableUnlockMode { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDemo { get; set; }
    }
}
