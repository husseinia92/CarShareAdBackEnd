using CarShareAd.MongoDB.Contracts;
using CarShareAd.MongoDB.Models;
using CarShareAd.VehicleGeolocations;
using MongoDB.Driver;

namespace CarShareAd.MongoDB.Repositories
{
    public class VehicleLocationRepository : IVehicleLocationRepository
    {
        private readonly IMongoDatabase _database;
        private readonly IMongoCollection<VehicleHistoryGeolocation> _locations;

        public VehicleLocationRepository(IMongoDatabase database)
        {
            _database = database;
            _locations = _database.GetCollection<VehicleHistoryGeolocation>("VehicleLocations");
        }

        public async Task CreateAsync(VehicleGeolocationDto location)
        {
            await _locations.InsertOneAsync(new VehicleHistoryGeolocation()
            {
                Lat = location.Latitude,
                VehicleId = Convert.ToString(location.VehicleId)!,
                Long = location.Longitude,
                Id = Guid.NewGuid().ToString(),
                DateTime = DateTime.Now,
                TabletId = Convert.ToString(location.TabletId)!,
                Accuracy = Convert.ToString(location.Accuracy)
            });
        }

        public async Task<VehicleGeolocationDto> GetAsync(string id)
        {
            var location = await _locations.Find(l => l.Id == id).FirstOrDefaultAsync();
            if (location == null) return default!;

            return new VehicleGeolocationDto()
            {
                Latitude = location.Lat,
                Longitude = location.Long,
                VehicleId = Guid.Parse(location.VehicleId),
                Accuracy = Convert.ToDouble(location.Accuracy),
                TabletId = Guid.Parse(location.TabletId),
                DateTime = location.DateTime
            };
        }

        public async Task<List<VehicleGeolocationDto>> ListAsync(VehicleListGeolocationDto vehicleListGeolocationDto)
        {
            var startDate = vehicleListGeolocationDto.StartDate.Date; 
            var endDate = vehicleListGeolocationDto.EndDate.Date.AddDays(1).AddTicks(-1);
            var filter = Builders<VehicleHistoryGeolocation>.Filter.And(
                Builders<VehicleHistoryGeolocation>.Filter.Gte(l => l.DateTime, startDate),
                Builders<VehicleHistoryGeolocation>.Filter.Lte(l => l.DateTime, endDate),
                Builders<VehicleHistoryGeolocation>.Filter.Eq(l => l.TabletId, vehicleListGeolocationDto.TabletId)
            );

            var locations = await _locations.Find(filter).ToListAsync();

            if (locations == null || locations.Count == 0) return [];

            return locations.Select(location => new VehicleGeolocationDto
            {
                Latitude = location.Lat,
                Longitude = location.Long,
                VehicleId = Guid.Parse(location.VehicleId),
                Accuracy = Convert.ToDouble(location.Accuracy),
                TabletId = Guid.Parse(location.TabletId),
                DateTime = location.DateTime
            }).ToList();
        }
    }
}
