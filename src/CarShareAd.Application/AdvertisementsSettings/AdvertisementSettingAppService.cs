using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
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
        public AdvertisementSettingAppService(IRepository<AdvertisementSetting, Guid> repository) 
            : base(repository)
        {
        }

        public override async Task<AdvertisementSettingDto> UpdateAsync(Guid id,
            CreateUpdateAdvertisementSettingDto input)
        {
            var advertisementSetting = await Repository.FirstOrDefaultAsync(e => e.Id == id);

            if (advertisementSetting != null)
            {
                StringBuilder sb = new();

                if (!string.IsNullOrWhiteSpace(input.NewsFeedUrl1))
                {
                    sb.Append(input.NewsFeedUrl1);
                }
                if (!string.IsNullOrWhiteSpace(input.NewsFeedUrl2))
                {
                    if (sb.Length > 0)
                    {
                        sb.Append(',');
                    }
                    sb.Append(input.NewsFeedUrl2);
                }
                if (!string.IsNullOrWhiteSpace(input.NewsFeedUrl3))
                {
                    if (sb.Length > 0)
                    {
                        sb.Append(',');
                    }
                    sb.Append(input.NewsFeedUrl3);
                }
                advertisementSetting.NewsFeedUrls = sb.Length > 0 ? sb.ToString() : string.Empty;

                sb = new StringBuilder();

                if (!string.IsNullOrWhiteSpace(input.WeatherUrl1))
                {
                    sb.Append(input.WeatherUrl1);
                }
                if (!string.IsNullOrWhiteSpace(input.WeatherUrl2))
                {
                    if (sb.Length > 0)
                    {
                        sb.Append(',');
                    }
                    sb.Append(input.WeatherUrl2);
                }
                if (!string.IsNullOrWhiteSpace(input.WeatherUrl3))
                {
                    if (sb.Length > 0)
                    {
                        sb.Append(',');
                    }
                    sb.Append(input.WeatherUrl3);
                }
                advertisementSetting.WeatherUrls = sb.Length > 0 ? sb.ToString() : string.Empty;

                advertisementSetting.DurationBetweenAdvertisementsInSeconds = input.DurationBetweenAdvertisementsInSeconds.GetValueOrDefault();
                advertisementSetting.DurationBetweenAdvertisementsSyncInSeconds = input.DurationBetweenAdvertisementsSyncInSeconds.GetValueOrDefault();
                advertisementSetting.DurationBetweenGeolocationUpdateInSeconds = input.DurationBetweenGeolocationUpdateInSeconds.GetValueOrDefault();
                advertisementSetting.DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds = input.DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds.GetValueOrDefault();
                advertisementSetting.DurationBetweenBatteryChargePercentageUpdateInSeconds = input.DurationBetweenBatteryChargePercentageUpdateInSeconds.GetValueOrDefault();
                advertisementSetting.DurationBetweenScreenBrightnessPercentageUpdateInSeconds = input.DurationBetweenScreenBrightnessPercentageUpdateInSeconds.GetValueOrDefault();
                advertisementSetting.FirstThresholdBatteryChargePercentageValue = input.FirstThresholdBatteryChargePercentageValue.GetValueOrDefault();
                advertisementSetting.SecondThresholdBatteryChargePercentageValue = input.SecondThresholdBatteryChargePercentageValue.GetValueOrDefault();
                advertisementSetting.ThirdThresholdBatteryChargePercentageValue = input.ThirdThresholdBatteryChargePercentageValue.GetValueOrDefault();    

                await Repository.UpdateAsync(advertisementSetting, autoSave: true);
            }

            return ObjectMapper.Map<AdvertisementSetting, AdvertisementSettingDto>(advertisementSetting);
        }
    }
}
