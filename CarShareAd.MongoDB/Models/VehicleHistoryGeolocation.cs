namespace CarShareAd.MongoDB.Models
{
    public class VehicleHistoryGeolocation
    {
        public string Id { get; set; }
        public DateTime DateTime { get; set; }
        public string Lat { get; set; }
        public string Long { get; set; }
        public string VehicleId { get; set; }
        public string TabletId { get; set; }
        public string Accuracy { get; set; }
    }
}
