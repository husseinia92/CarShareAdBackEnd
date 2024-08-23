using System;

namespace CarShareAd.VehicleGeolocations
{
    public class VehicleGeolocationDto
    {
        public Guid VehicleId { get; set; }
        public Guid TabletId { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public double Accuracy { get; set; }
        public DateTime DateTime { get; set; }
    }
}
