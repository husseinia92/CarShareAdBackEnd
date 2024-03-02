using CarShareAd.Permissions;
using CarShareAd.Utilities;
using CarShareAd.Vehicles;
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
                GeneralUtility generalUtility = new();
                StringBuilder sb = new();
                if (!await generalUtility.IsValidUrlAsync(input.NewsFeedUrl1)) 
                {
                    throw new InvalidURLException(input.NewsFeedUrl1);
                }
                if (!await generalUtility.IsValidUrlAsync(input.NewsFeedUrl2))
                {
                    throw new InvalidURLException(input.NewsFeedUrl2);
                }
                if (!await generalUtility.IsValidUrlAsync(input.NewsFeedUrl3))
                {
                    throw new InvalidURLException(input.NewsFeedUrl3);
                }
                if (!await generalUtility.IsValidUrlAsync(input.WeatherUrl1))
                {
                    throw new InvalidURLException(input.WeatherUrl1);
                }
                if (!await generalUtility.IsValidUrlAsync(input.WeatherUrl2))
                {
                    throw new InvalidURLException(input.WeatherUrl2);
                }
                if (!await generalUtility.IsValidUrlAsync(input.WeatherUrl3))
                {
                    throw new InvalidURLException(input.WeatherUrl3);
                }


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

                advertisementSetting.DurationBetweenAdvertisementsInSeconds = input.DurationBetweenAdvertisementsInSeconds;
                advertisementSetting.DurationBetweenAdvertisementsSyncInSeconds = input.DurationBetweenAdvertisementsSyncInSeconds;
                advertisementSetting.DurationBetweenGeolocationUpdateInSeconds = input.DurationBetweenGeolocationUpdateInSeconds;
                advertisementSetting.DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds = input.DurationBetweenAdvertisementsDisplayStatisticsUpdateInSeconds;
                advertisementSetting.DurationBetweenBatteryChargePercentageUpdateInSeconds = input.DurationBetweenBatteryChargePercentageUpdateInSeconds;
                advertisementSetting.DurationBetweenScreenBrightnessPercentageUpdateInSeconds = input.DurationBetweenScreenBrightnessPercentageUpdateInSeconds;
                advertisementSetting.FirstThresholdBatteryChargePercentageValue = input.FirstThresholdBatteryChargePercentageValue; 
                advertisementSetting.SecondThresholdBatteryChargePercentageValue = input.SecondThresholdBatteryChargePercentageValue;
                advertisementSetting.ThirdThresholdBatteryChargePercentageValue = input.ThirdThresholdBatteryChargePercentageValue;    

                await Repository.UpdateAsync(advertisementSetting, autoSave: true);
            }

            return ObjectMapper.Map<AdvertisementSetting, AdvertisementSettingDto>(advertisementSetting);
        }
    }
}
