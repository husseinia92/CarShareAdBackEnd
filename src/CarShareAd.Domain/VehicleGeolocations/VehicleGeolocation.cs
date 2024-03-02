using CarShareAd.Vehicles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace CarShareAd.VehicleGeolocations
{
    public class VehicleGeolocation : AggregateRoot<Guid>
    {
        public VehicleGeolocation()
        {
            
        }
        public VehicleGeolocation(Guid vehicleId, string latitude, string longitude)
        {
            Id=Guid.NewGuid();
            VehicleId=vehicleId;
            Latitude=latitude;
            Longitude=longitude;
        }
        public Guid VehicleId { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
    }
}
