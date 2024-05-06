using CarShareAd.Enums;
using CarShareAd.Tablets;
using CarShareAd.VehicleGeolocations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.Vehicles
{
    public class Vehicle : FullAuditedAggregateRoot<Guid>
    {
        public int UniqueNumber { get; set; }
        public string DriverName { get; set; }
        public string DriverPhoneNumber { get; set; }
        public string DriverAddress { get; set; }
        public string PlateNumber { get; set; }
        public int TabletsCount { get; set; }
        public string DriverAppUserName { get; set; }
        public double DriverAppRating { get; set; }
        public string DriverAppName { get; set; }
        public DateTime WorkingStartDate { get; set; }
        public DateTime WorkingEndDate { get; set; }
        public DriverStatus Status { get; set; }
        public double AvgDailyWorkingHours { get; set; }
        public ICollection<Tablet> Tablets { get; set; }
        public VehicleGeolocation VehicleGeolocation { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
    }
}
