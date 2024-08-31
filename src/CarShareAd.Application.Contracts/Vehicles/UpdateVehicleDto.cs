using CarShareAd.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace CarShareAd.Vehicles
{
    public class UpdateVehicleDto
    {
        [Required]
        [StringLength(100)]
        public string DriverName { get; set; }
        [Required]
        [StringLength(50)]
        [DataType(DataType.PhoneNumber)]
        public string DriverPhoneNumber { get; set; }
        [Required]
        public double AvgDailyWorkingHours { get; set; }
        [StringLength(500)]
        [Required]
        public string DriverAddress { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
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
        [Required]
        [StringLength(50)]
        public string DriverCliQUserName { get; set; }
        [Required]
        [StringLength(100)]
        public string Make { get; set; }
        [Required]
        [StringLength(100)]
        public string Model { get; set; }
        [Required]
        [Range(2010, 2050)]
        public int Year { get; set; }
        public DriverStatus Status { get; set; }
    }
}