using CarShareAd.Enums;
using System;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.TabletsHealth
{
    public class TabletHealthDto : AuditedEntityDto<Guid>
    {
        public Guid TabletId { get; set; }
        public int TabletUniqueNumber { get; set; }
        public int VehicleUniqueNumber { get; set; }
        public string DriverName { get; set; }
        public string DriverPhoneNumber { get; set; }
        public DateTime RecentUpdateDate { get; set; }
        public int SecondsSinceLastUpdate { get; set; }
        public HealthType HealthType { get; set; }
        public string HealthValue { get; set; }
        public HealthUpdateStatus HealthUpdateStatus { get; set; }
        public HealthValueStatus HealthValueStatus { get; set; }
    }
}
