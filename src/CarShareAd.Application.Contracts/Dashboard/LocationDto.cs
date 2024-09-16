using System;

namespace CarShareAd.Dashboard
{
    public class LocationDto
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }

    public class DapperLocation
    {
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public DateTime LastModificationTime { get; set; }
    }
}
