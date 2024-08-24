using Microsoft.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Volo.Abp.AspNetCore.SignalR;
using CarShareAd.Dashboard;

namespace CarShareAd.Web
{
    public class LocationHub : AbpHub
    {
        public async Task SendMessage(LocationDto[] locations)
        {
            await Clients.All.SendAsync("ReceiveMessage", locations);
        }
    }
}
