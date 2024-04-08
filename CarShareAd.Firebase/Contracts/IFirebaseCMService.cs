using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Firebase.Contracts
{
    public interface IFirebaseCMService
    {
        Task SendNotificationByTopic(string topic, object data);
        Task RegisterToTopic(string registrationToken, string topic);
        Task RegisterListToTopic(List<string> registrationTokens, string topic);
        Task UnRegisterToTopic(string registrationToken, string topic);
    }
}
