using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.VehicleGeolocations
{
    public class VehicleGeolocation : FullAuditedAggregateRoot<Guid>
    {
        public Guid VehicleId { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public double Accuracy { get; set; }
    }
}
