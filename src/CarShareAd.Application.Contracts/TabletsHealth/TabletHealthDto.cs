using CarShareAd.Enums;
using System;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.TabletsHealth
{
    public class TabletHealthDto : AuditedEntityDto<Guid>
    {
        public int TabletUniqueNumber { get; set; }
        public int VehicleUniqueNumber { get; set; }
        public string DriverName { get; set; }
        public string DriverPhoneNumber { get; set; }
        public DateTime RecentUpdateDate { get; set; }
        public int SecondsSinceLastUpdate { get; set; }
        public HealthType Type { get; set; }
        public string Value { get; set; }
        public HealthUpdateStatus UpdateStatus { get; set; }
        public HealthValueStatus ValueStatus { get; set; }
    }
}
