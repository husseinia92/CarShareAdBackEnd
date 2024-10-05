using CarShareAd.Advertisements;
using CarShareAd.Enums;
using CarShareAd.Firebase.Contracts;
using CarShareAd.Notification;
using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Repositories;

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
        private readonly IBlobContainer<DefaultAdvertisementContainer> _blobContainer;

        public AdvertisementSettingAppService(IRepository<AdvertisementSetting, Guid> repository,
            IFirebaseCMService firebaseCMService, IConfiguration configuration,
            IBlobContainer<DefaultAdvertisementContainer> blobContainer)
            : base(repository)
        {
            _firebaseCMService = firebaseCMService;
            _configuration = configuration;
            _blobContainer = blobContainer;
        }

        public override async Task<AdvertisementSettingDto> UpdateAsync(Guid id, CreateUpdateAdvertisementSettingDto input)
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
                advertisementSetting.LastModificationTime = DateTime.Now;
                if (input.HasDefaultAdvertisementFile)
                {
                    advertisementSetting.DefaultAdvertisementFileName = input.DefaultAdvertisementFile!.FileName;
                    advertisementSetting.DefaultAdvertisementFileType = input.DefaultAdvertisementFile.ContentType.ToLower();
                }

                await Repository.UpdateAsync(advertisementSetting, autoSave: true);

                if (input.HasDefaultAdvertisementFile)
                {
                    using var defaultAdvertisementStream = new MemoryStream();
                    input.DefaultAdvertisementFile!.CopyTo(defaultAdvertisementStream);
                    var bytes = defaultAdvertisementStream.ToArray();
                    var blobName = string.Concat(advertisementSetting.Id!, "_default",
                        advertisementSetting.LastModificationTime.GetValueOrDefault().Ticks, "AD",
                        Path.GetExtension(input.DefaultAdvertisementFile.FileName)).ToString();
                    await _blobContainer.SaveAsync(blobName, bytes, true);
                }

                var notification = new EntityChangeNotification()
                {
                    EntityType = NotificationEntityType.Settings,
                    NotificationType = NotificationType.Update
                };
                string topic = _configuration.GetSection("Firebase:Topic").Value!;
                await _firebaseCMService.SendNotificationByTopic(topic, notification);
            }

            return ObjectMapper.Map<AdvertisementSetting, AdvertisementSettingDto>(advertisementSetting!);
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
            if (input.HasDefaultAdvertisementFile)
            {
                advertisementSetting.DefaultAdvertisementFileName = input.DefaultAdvertisementFile!.FileName;
                advertisementSetting.DefaultAdvertisementFileType = input.DefaultAdvertisementFile.ContentType.ToLower();
            }

            await Repository.InsertAsync(advertisementSetting, autoSave: true);

            if (input.HasDefaultAdvertisementFile)
            {
                using var defaultAdvertisementStream = new MemoryStream();
                input.DefaultAdvertisementFile!.CopyTo(defaultAdvertisementStream);
                var bytes = defaultAdvertisementStream.ToArray();
                var blobName = string.Concat(advertisementSetting.Id!, "_default",
                    advertisementSetting.CreationTime.Ticks, "AD",
                    Path.GetExtension(input.DefaultAdvertisementFile.FileName)).ToString();
                await _blobContainer.SaveAsync(blobName, bytes, true);
            }

            return ObjectMapper.Map<AdvertisementSetting, AdvertisementSettingDto>(advertisementSetting);
        }

        private static string CombineUrls(params string[] urls)
        {
            var nonEmptyUrls = urls.Where(url => !string.IsNullOrWhiteSpace(url));
            return string.Join(',', nonEmptyUrls);
        }
    }
}
