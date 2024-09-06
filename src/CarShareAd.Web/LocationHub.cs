using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using CarShareAd.Dashboard;
using System.Collections.Concurrent;
using System;
using Volo.Abp.AspNetCore.SignalR;

namespace CarShareAd.Web
{
    public class LocationHub : AbpHub
    {
        public override Task OnConnectedAsync()
        {
            var advertisementId = Context.GetHttpContext().Request.Query["advertisementId"].ToString();
            if (!string.IsNullOrEmpty(advertisementId))
            {
                ClientManager.AddClient(Context.ConnectionId, advertisementId);
            }
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            ClientManager.RemoveClient(Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }
    }   
}
