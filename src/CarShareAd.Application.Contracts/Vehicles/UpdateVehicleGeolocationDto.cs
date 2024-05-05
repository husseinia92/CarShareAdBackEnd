using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarShareAd.Vehicles
{
    public class UpdateVehicleGeolocationDto
    {
        [Required]
        public Guid TabletId { get; set; }
        [Required]
        public string Latitude { get; set; }
        [Required]
        public string Longitude { get; set; }
        public double Accuracy { get; set; }
    }
}
