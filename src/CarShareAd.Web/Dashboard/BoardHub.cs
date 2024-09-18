using System.Threading.Tasks;
using System;
using Volo.Abp.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR;

namespace CarShareAd.Web.Dashboard
{
    public class BoardHub : AbpHub
    {
        public override Task OnConnectedAsync()
        {
            var advertisementId = Context.GetHttpContext().Request.Query["advertisementId"].ToString();
            var startDate = Context.GetHttpContext().Request.Query["startDate"].ToString();
            var language = Context.GetHttpContext().Request.Query["lang"].ToString();
            if (!string.IsNullOrEmpty(advertisementId))
            {
                ClientManager.AddClient(Context.ConnectionId,
                    new HubQueryData()
                    {
                        AdvertisementId = advertisementId,
                        Language = language ?? "EN",
                        StartDate = !string.IsNullOrEmpty(startDate) ? DateTime.Parse(startDate) 
                        : DateTime.MinValue
                    });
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
