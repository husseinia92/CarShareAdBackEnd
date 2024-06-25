using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.AdvertisementsSettings
{
    [Authorize]
    [RemoteService(IsEnabled = false)]
    public class AdvertisementSettingMobileAppService(IRepository<AdvertisementSetting, Guid> repository) : CarShareAdAppService, IAdvertisementSettingMobileAppService
    {
        protected readonly IRepository<AdvertisementSetting, Guid> _repository = repository;

        public async Task<AdvertisementSettingMobileDto> GetAsync()
        {
            var settings = await _repository.GetListAsync();
            if (settings == null || settings.Count == 0) 
            {
                throw new WrongAdvertisementSettingsException();
            }
            var result = ObjectMapper.Map<AdvertisementSetting, AdvertisementSettingMobileDto>(settings.FirstOrDefault());
            var setting = settings.FirstOrDefault();

            result.NewsFeedUrls = SplitAndAssign(setting.NewsFeedUrls);
            result.WeatherUrls = SplitAndAssign(setting.WeatherUrls);
            result.EntertainmentUrls = SplitAndAssign(setting.EntertainmentUrls);

            return result;
        }

        private List<string> SplitAndAssign(string urls)
        {
            if (!string.IsNullOrWhiteSpace(urls))
            {
                return [.. urls.Split(",")];
            }
            else
            {
                return [];
            }
        }
    }
}
