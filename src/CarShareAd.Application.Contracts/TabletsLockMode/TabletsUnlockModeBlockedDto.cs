using System;

namespace CarShareAd.TabletsLockMode
{
    public class TabletsUnlockModeBlockedDto
    {
        public Guid TabletId { get; set; }
        public int TabletUniqueNumber {  get; set; }
        public int VehicleUniqueNumber { get; set; }
        public string DriverName { get; set; }
        public string DriverPhoneNumber { get; set; }
        public DateTime BlockDate { get; set; }
    }
}
