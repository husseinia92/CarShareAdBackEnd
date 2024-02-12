using CarShareAd.Enums;
using CarShareAd.Localization;
using Microsoft.Extensions.Localization;
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities;

namespace CarShareAd.Vehicles
{
    public class CreateUpdateVehicleDto 
    {
        [Required]
        [StringLength(100)]
        public string DriverName { get; set; }
        [Required]
        [StringLength(50)]
        public string DriverPhoneNumber { get; set; }
        [Required]
        public double AvgDailyWorkingHours { get; set; }
        [StringLength(500)]
        public string DriverAddress { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime WorkingStartDate { get; set; }
        [Required]
        [StringLength(100)]
        public string DriverAppName { get; set; } 
        [Required]
        public double DriverAppRating { get; set; } 
        [Required]
        [StringLength(50)]
        public string PlateNumber { get; set; }
        [Required]
        [StringLength(100)]
        public string DriverAppUserName { get; set; }
        public DriverStatus Status { get; set; }
    }
}