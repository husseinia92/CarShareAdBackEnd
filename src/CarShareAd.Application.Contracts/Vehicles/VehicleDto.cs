using CarShareAd.Enums;
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace CarShareAd.Vehicles
{
    public class VehicleDto : AuditedEntityDto<Guid>
    {
        public double AvgDailyWorkingHours { get; set; }
        public string DriverAddress { get; set; }
        public string DriverAppName { get; set; }
        public double DriverAppRating { get; set; }
        public string PlateNumber { get; set; }
        public string DriverAppUserName { get; set;}
        public DateTime CreationTime { get; set; }
        public DateTime WorkingStartDate { get; set; }
        public int UniqueNumber { get; set; } 
        public string DriverName { get; set; } 
        public string DriverPhoneNumber { get; set; }
        public string DriverCliQUserName { get; set; }
        public int TabletsCount { get; set; }
        public DriverStatus Status { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
    }
}
