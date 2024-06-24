using System;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.TabletsLockMode
{
    public class TabletsUnlockModeBlockedDto : AuditedEntityDto<Guid>
    {
        public Guid TabletId { get; set; }
        public int TabletUniqueNumber {  get; set; }
        public int VehicleUniqueNumber { get; set; }
        public string DriverName { get; set; }
        public string DriverPhoneNumber { get; set; }
        public DateTime BlockDate { get; set; }
    }
}
