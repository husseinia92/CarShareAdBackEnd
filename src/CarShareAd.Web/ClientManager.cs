using System.Collections.Concurrent;
using System.Collections.Generic;

namespace CarShareAd.Web
{
    public static class ClientManager
    {
        private static readonly ConcurrentDictionary<string, string> Connections = new();

        public static void AddClient(string connectionId, string advertisementId)
        {
            Connections[connectionId] = advertisementId;
        }

        public static void RemoveClient(string connectionId)
        {
            Connections.TryRemove(connectionId, out _);
        }

        public static IEnumerable<KeyValuePair<string, string>> GetAllClients()
        {
            return Connections;
        }
    }
}
