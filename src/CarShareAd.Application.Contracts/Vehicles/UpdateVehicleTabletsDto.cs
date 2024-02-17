using CarShareAd.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarShareAd.Vehicles
{
    public class UpdateVehicleTabletsDto
    {
        public int TabletsCount { get; set; }   
        public DriverStatus DriverStatus { get; set; }
    }
}
