using CarShareAd.MongoDB.Models;
using MongoDB.Driver;
using Volo.Abp.Data;
using Volo.Abp.MongoDB;

namespace CarShareAd.MongoDB.MongoDbCore
{
    [ConnectionStringName("VehicleLocations")]
    public class VehicleLocationDbContext : AbpMongoDbContext
    {
        public IMongoCollection<VehicleHistoryGeolocation> VehicleLocations => Collection<VehicleHistoryGeolocation>();
    }
}
