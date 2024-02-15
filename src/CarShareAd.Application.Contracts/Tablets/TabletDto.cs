using CarShareAd.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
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
    }
}
