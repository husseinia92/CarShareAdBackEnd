using System.Collections.Concurrent;
using System.Collections.Generic;

namespace CarShareAd.Web
{
    public static class ClientManager
    {
        private static readonly ConcurrentDictionary<string, HubQueryData> Connections = new();

        public static void AddClient(string connectionId, HubQueryData data)
        {
            Connections[connectionId] = data;
        }

        public static void RemoveClient(string connectionId)
        {
            Connections.TryRemove(connectionId, out _);
        }

        public static IEnumerable<KeyValuePair<string, HubQueryData>> GetAllClients()
        {
            return Connections;
        }
    }

    public class HubQueryData
    {
        public string AdvertisementId { get; set; }
        public string Language { get; set; }
        public string StartDate { get; set; }
    }
}
