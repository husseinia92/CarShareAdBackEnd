using CarShareAd.Firebase.Contracts;
using CarShareAd.Firebase.FlatDictionary;
using FirebaseAdmin.Messaging;
using Volo.Abp.DependencyInjection;

namespace CarShareAd.Firebase.Services
{
    public class FirebaseCMService : IFirebaseCMService, ISingletonDependency
    {
        private readonly IFlatDictionaryProvider _flatDictionaryProvider;
        public FirebaseCMService(IFlatDictionaryProvider flatDictionaryProvider)
        {
            _flatDictionaryProvider = flatDictionaryProvider;
        }

        public async Task SendNotificationByTopic(string topic,object data)
        {
            // The topic name can be optionally prefixed with "/topics/".

            // See documentation on defining a message payload.
            var dictionary = _flatDictionaryProvider.Execute(data);
            var message = new Message()
            {
                Data = dictionary,
                Topic = topic,
            };

            // Send a message to the devices subscribed to the provided topic.
            string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
        }

        public async Task RegisterToTopic(string registrationToken, string topic)
        {
            // These registration tokens come from the client FCM SDKs.
            var registrationTokens = new List<string>()
{
    registrationToken
};
            // Subscribe the devices corresponding to the registration tokens to the
            // topic
            var response = await FirebaseMessaging.DefaultInstance.SubscribeToTopicAsync(
                registrationTokens, topic);
        }

        public async Task UnRegisterToTopic(string registrationToken, string topic)
        {
            // These registration tokens come from the client FCM SDKs.
            var registrationTokens = new List<string>()
{
    registrationToken
};
            // Subscribe the devices corresponding to the registration tokens to the
            // topic
            var response = await FirebaseMessaging.DefaultInstance.UnsubscribeFromTopicAsync(
                registrationTokens, topic);
        }
        public async Task RegisterListToTopic(List<string> registrationTokens, string topic)
        {
            // These registration tokens come from the client FCM SDKs.
            // Subscribe the devices corresponding to the registration tokens to the
            // topic
            var response = await FirebaseMessaging.DefaultInstance.SubscribeToTopicAsync(
                registrationTokens, topic);
        }

        public async Task SendNotificationByToken(string token, object data)
        {

            var dictionary = _flatDictionaryProvider.Execute(data);
            var message = new Message()
            {
                Data = dictionary,
                Token = token
            };

            string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
        }
    }
}
