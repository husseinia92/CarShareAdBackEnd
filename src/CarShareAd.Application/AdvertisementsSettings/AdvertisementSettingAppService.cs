using CarShareAd.Advertisements;
using CarShareAd.Enums;
using CarShareAd.Firebase.Contracts;
using CarShareAd.Notification;
using CarShareAd.Permissions;
using CarShareAd.Utilities;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace CarShareAd.AdvertisementsSettings
{
    [Authorize(CarShareAdPermissions.AdvertisementsSettings.Default)]
    public class AdvertisementSettingAppService :
    CrudAppService<
        AdvertisementSetting,
        AdvertisementSettingDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateAdvertisementSettingDto>,
    IAdvertisementSettingAppService
    {
        private readonly IFirebaseCMService _firebaseCMService;
        private readonly IConfiguration _configuration;

        public AdvertisementSettingAppService(IRepository<AdvertisementSetting, Guid> repository,
            IFirebaseCMService firebaseCMService, IConfiguration configuration)
            : base(repository)
        {
            _firebaseCMService = firebaseCMService;
            _configuration = configuration;
        }

        public override async Task<AdvertisementSettingDto> UpdateAsync(Guid id,
            CreateUpdateAdvertisementSettingDto input)
        {
            var advertisementSetting = await Repository.FirstOrDefaultAsync(e => e.Id == id);

            if (advertisementSetting != null)
            {
                advertisementSetting.NewsFeedUrls = CombineUrls(input.NewsFeedUrl1, input.NewsFeedUrl2, input.NewsFeedUrl3);
                advertisementSetting.WeatherUrls = CombineUrls(input.WeatherUrl1, input.WeatherUrl2, input.WeatherUrl3);
                advertisementSetting.EntertainmentUrls = CombineUrls(input.EntertainmentUrl1, input.EntertainmentUrl2, input.EntertainmentUrl3);
                advertisementSetting.DurationBetweenAdvertisementsInSeconds = input.DurationBetweenAdvertisementsInSeconds;
                advertisementSetting.DurationBetweenAdvertisementsSyncInSeconds = input.DurationBetweenAdvertisementsSyncInSeconds;
                advertisementSetting.DurationBetweenGeolocationUpdateInSeconds = input.DurationBetweenGeolocationUpdateInSeconds;
                advertisementSetting.DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds = input.DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds;
                advertisementSetting.DurationBetweenBatteryChargePercentageUpdateInSeconds = input.DurationBetweenBatteryChargePercentageUpdateInSeconds;
                advertisementSetting.DurationBetweenScreenBrightnessPercentageUpdateInSeconds = input.DurationBetweenScreenBrightnessPercentageUpdateInSeconds;
                advertisementSetting.DurationBetweenAdvertisementsSyncInSeconds = input.DurationBetweenAdvertisementsSyncInSeconds;
                advertisementSetting.DurationBetweenAdvertisementSettingSyncInSeconds = input.DurationBetweenAdvertisementSettingSyncInSeconds;
                advertisementSetting.DefaultDurationUpdateSyncInSeconds = input.DefaultDurationUpdateSyncInSeconds;
                advertisementSetting.FirstThresholdBatteryChargePercentageValue = input.FirstThresholdBatteryChargePercentageValue;
                advertisementSetting.SecondThresholdBatteryChargePercentageValue = input.SecondThresholdBatteryChargePercentageValue;
                advertisementSetting.ThirdThresholdBatteryChargePercentageValue = input.ThirdThresholdBatteryChargePercentageValue;
                advertisementSetting.LeadUrl = input.LeadUrl;
                advertisementSetting.VoucherUrl = input.VoucherUrl;
                advertisementSetting.ExternalResourceUrl = input.ExternalResourceURL;

                await Repository.UpdateAsync(advertisementSetting, autoSave: true);

                var notification = new EntityChangeNotification()
                {
                    EntityType = NotificationEntityType.Settings,
                    NotificationType = NotificationType.Update
                };
                string topic = _configuration.GetSection("Firebase:Topic").Value!;
                await _firebaseCMService.SendNotificationByTopic(topic, notification);
            }

            return ObjectMapper.Map<AdvertisementSetting, AdvertisementSettingDto>(advertisementSetting);
        }

        public override async Task<AdvertisementSettingDto> CreateAsync(CreateUpdateAdvertisementSettingDto input)
        {
            AdvertisementSetting advertisementSetting = new()
            {
                NewsFeedUrls = CombineUrls(input.NewsFeedUrl1, input.NewsFeedUrl2, input.NewsFeedUrl3),
                WeatherUrls = CombineUrls(input.WeatherUrl1, input.WeatherUrl2, input.WeatherUrl3),
                EntertainmentUrls = CombineUrls(input.EntertainmentUrl1, input.EntertainmentUrl2, input.EntertainmentUrl3),
                DurationBetweenAdvertisementsInSeconds = input.DurationBetweenAdvertisementsInSeconds,
                DurationBetweenAdvertisementsSyncInSeconds = input.DurationBetweenAdvertisementsSyncInSeconds,
                DurationBetweenGeolocationUpdateInSeconds = input.DurationBetweenGeolocationUpdateInSeconds,
                DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds = input.DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds,
                DurationBetweenBatteryChargePercentageUpdateInSeconds = input.DurationBetweenBatteryChargePercentageUpdateInSeconds,
                DurationBetweenScreenBrightnessPercentageUpdateInSeconds = input.DurationBetweenScreenBrightnessPercentageUpdateInSeconds,
                DurationBetweenAdvertisementSettingSyncInSeconds = input.DurationBetweenAdvertisementSettingSyncInSeconds,
                DefaultDurationUpdateSyncInSeconds = input.DefaultDurationUpdateSyncInSeconds,
                FirstThresholdBatteryChargePercentageValue = input.FirstThresholdBatteryChargePercentageValue,
                SecondThresholdBatteryChargePercentageValue = input.SecondThresholdBatteryChargePercentageValue,
                ThirdThresholdBatteryChargePercentageValue = input.ThirdThresholdBatteryChargePercentageValue,
                LeadUrl = input.LeadUrl,
                VoucherUrl = input.VoucherUrl,
                ExternalResourceUrl = input.ExternalResourceURL
            };

            await Repository.InsertAsync(advertisementSetting, autoSave: true);

            return ObjectMapper.Map<AdvertisementSetting, AdvertisementSettingDto>(advertisementSetting);
        }

        private static string CombineUrls(params string[] urls)
        {
            var nonEmptyUrls = urls.Where(url => !string.IsNullOrWhiteSpace(url));
            return string.Join(',', nonEmptyUrls);
        }
    }
}
