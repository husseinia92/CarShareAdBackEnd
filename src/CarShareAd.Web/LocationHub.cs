using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using CarShareAd.Dashboard;
using Volo.Abp.AspNetCore.SignalR;

namespace CarShareAd.Web
{
    public class LocationHub : AbpHub
    {
        public async Task SendMessage(LocationDto[] locations)
        {
            await Clients.All.SendAsync("ReceiveLocations", locations);
        }
    }
}
