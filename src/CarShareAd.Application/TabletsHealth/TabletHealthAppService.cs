using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarShareAd.AdvertisementLeads;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Enums;
using CarShareAd.Permissions;
using CarShareAd.Tablets;
using CarShareAd.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace CarShareAd.TabletsHealth
{
    [Authorize(CarShareAdPermissions.TabletsHealth.Default)]
    public class TabletHealthAppService :
       CrudAppService<
           TabletHealth,
           TabletHealthDto,
           Guid,
           TabletHealthSearchFilterDto,
           object>,
       ITabletHealthAppService
    {
        private readonly ITabletAppService _tabletAppService;
        private readonly IRepository<AdvertisementSetting> _advertisementSettingRepository;
        private readonly IConfiguration _configuration;
        private AdvertisementSetting _cachedSettings;
        private int _healthUpdateStatusNormallyMin;
        private int _healthUpdateStatusNormallyMax;
        private int _healthUpdateStatusOverdueMin;
        private int _healthUpdateStatusOverdueMax;
        private int _healthUpdateStatusAbnormallyMin;
        private int _healthChargingValueStatusGoodMin;
        private int _healthChargingValueStatusNeutralMin;
        private int _healthChargingValueStatusNeutralMax;
        private int _healthChargingValueStatusBadMin;
        private int _healthBrightnessValueStatusGoodMin;
        private int _healthBrightnessValueStatusNeutralMin;
        private int _healthBrightnessValueStatusNeutralMax;
        private int _healthBrightnessValueStatusBadMin;

        public TabletHealthAppService(IRepository<TabletHealth, Guid> repository, ITabletAppService tabletAppService,
            IRepository<AdvertisementSetting> advertisementSettingRepository, IConfiguration configuration)
            : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.TabletsHealth.Default;
            GetListPolicyName = CarShareAdPermissions.TabletsHealth.Default;
            _tabletAppService = tabletAppService;
            _advertisementSettingRepository = advertisementSettingRepository;
            _configuration = configuration;
            LoadConfigurationValues().Wait();
        }

        private async Task LoadConfigurationValues()
        {
            if (!int.TryParse(_configuration["TabletsHealth:HealthUpdateStatusNormallyRangeWithin"]!.Split('-')[0], out _healthUpdateStatusNormallyMin) ||
                !int.TryParse(_configuration["TabletsHealth:HealthUpdateStatusNormallyRangeWithin"]!.Split('-')[1], out _healthUpdateStatusNormallyMax) ||
                !int.TryParse(_configuration["TabletsHealth:HealthUpdateStatusOverdueRangeWithin"]!.Split('-')[0], out _healthUpdateStatusOverdueMin) ||
                !int.TryParse(_configuration["TabletsHealth:HealthUpdateStatusOverdueRangeWithin"]!.Split('-')[1], out _healthUpdateStatusOverdueMax) ||
                !int.TryParse(_configuration["TabletsHealth:HealthUpdateStatusAbnormallyRangeIsGreaterThan"], out _healthUpdateStatusAbnormallyMin) ||
                !int.TryParse(_configuration["TabletsHealth:HealthChargingValueStatusGoodRangeIsGreaterThan"], out _healthChargingValueStatusGoodMin) ||
                !int.TryParse(_configuration["TabletsHealth:HealthChargingValueStatusNeutralRangeWithin"]!.Split('-')[0], out _healthChargingValueStatusNeutralMin) ||
                !int.TryParse(_configuration["TabletsHealth:HealthChargingValueStatusNeutralRangeWithin"]!.Split('-')[1], out _healthChargingValueStatusNeutralMax) ||
                !int.TryParse(_configuration["TabletsHealth:HealthChargingValueStatusBadRangeIsLessThan"], out _healthChargingValueStatusBadMin) ||
                !int.TryParse(_configuration["TabletsHealth:HealthBrightnessValueStatusGoodRangeIsGreaterThan"], out _healthBrightnessValueStatusGoodMin) ||
                !int.TryParse(_configuration["TabletsHealth:HealthBrightnessValueStatusNeutralRangeWithin"]!.Split('-')[0], out _healthBrightnessValueStatusNeutralMin) ||
                !int.TryParse(_configuration["TabletsHealth:HealthBrightnessValueStatusNeutralRangeWithin"]!.Split('-')[1], out _healthBrightnessValueStatusNeutralMax) ||
                !int.TryParse(_configuration["TabletsHealth:HealthBrightnessValueStatusBadRangeIsLessThan"], out _healthBrightnessValueStatusBadMin))
            {
                throw new Exception("Failed to parse tablet health configuration values");
            }
        }

        public override async Task<PagedResultDto<TabletHealthDto>> GetListAsync(TabletHealthSearchFilterDto input)
        {
            PagedResultDto<TabletHealthDto> healthDtos = new();

            if (input.IsFilteringByDates)
            {
                if (input.StartDate > input.EndDate)
                {
                    throw new WrongEndDateException();
                }
            }

            var queryable = await Repository.GetQueryableAsync();
            var query = queryable
                .WhereIf(input.IsFilteringByHealthType, e => e.Type == (HealthType)input.HealthType)
                .WhereIf(input.IsFilteringByStartDate, e => e.CreationTime >= input.StartDate.GetValueOrDefault())
                .WhereIf(input.IsFilteringByEndDate, e => e.CreationTime <= input.EndDate.GetValueOrDefault().AddDays(1).AddSeconds(-1))
                .WhereIf(input.IsFilteringByTabletId, e => e.TabletId == input.TabletId)
                .OrderBy(health => input.Sorting ?? nameof(TabletHealth.CreationTime).ToLower());

            var count = await AsyncExecuter
               .CountAsync(input.IsAnyFilterApplied ? query : queryable);
            var healthList = await AsyncExecuter.ToListAsync(query.PageBy(input));
            healthDtos.Items = ObjectMapper.Map<List<TabletHealth>, List<TabletHealthDto>>(healthList);
            healthDtos.TotalCount = count;

            if (input != null && !string.IsNullOrWhiteSpace(input.Filter))
            {
                var tabletsByFilter = new List<TabletHealthDto>();
                var tabletSearchFilterDto = ObjectMapper.Map<TabletHealthSearchFilterDto, TabletSearchFilterDto>(input);
                tabletSearchFilterDto.Sorting = "uniqueNumber desc";
                var tabletsDto = await _tabletAppService.GetListAsync(tabletSearchFilterDto);
                foreach (var tabletDto in tabletsDto.Items)
                {
                    var isAdded = healthDtos.Items.Any(e => e.Id == tabletDto.Id);
                    if (!isAdded)
                    {
                        var tabletByFilter = ObjectMapper.Map<TabletDto, TabletHealthDto>(tabletDto);
                        tabletsByFilter.Add(tabletByFilter);
                    }
                }

                healthDtos.Items = [.. healthDtos.Items, .. tabletsByFilter.AsEnumerable()];
                healthDtos.TotalCount += tabletsByFilter.Count;
            }

            foreach (var healthDto in healthDtos.Items)
            {
                var tablet = await _tabletAppService.GetAsync(healthDto.TabletId);
                var matchingHealthDto = healthDtos.Items.FirstOrDefault(e => e.Id == healthDto.Id);
                if (matchingHealthDto != null)
                {
                    matchingHealthDto.DriverName = tablet.DriverName;
                    matchingHealthDto.DriverPhoneNumber = tablet.DriverPhoneNumber;
                    matchingHealthDto.TabletUniqueNumber = tablet.UniqueNumber;
                    matchingHealthDto.VehicleUniqueNumber = tablet.VehicleUniqueNumber;
                    matchingHealthDto.HealthUpdateStatus = await GetHealthUpdateStatusAsync(matchingHealthDto);
                    matchingHealthDto.HealthValueStatus = GetHealthValueStatus(matchingHealthDto);
                }
            }

            GeneralUtility utility = new();
            healthDtos.Items = await utility.OrderListAsync(healthDtos, input.Sorting!);

            return healthDtos;
        }

        private async Task<HealthUpdateStatus> GetHealthUpdateStatusAsync(TabletHealthDto tabletHealthDto)
        {
            if (_cachedSettings == null)
            {
                _cachedSettings = await _advertisementSettingRepository.FirstOrDefaultAsync();

                if (_cachedSettings == null)
                {
                    return HealthUpdateStatus.Unknown;
                }
            }

            int valueToCompare = 0;

            switch (tabletHealthDto.HealthType)
            {
                case HealthType.Charging:
                    if (_cachedSettings.DurationBetweenBatteryChargePercentageUpdateInSeconds == 0 &&
                        _cachedSettings.DefaultDurationUpdateSyncInSeconds == 0)
                    {
                        return HealthUpdateStatus.Unknown;
                    }
                    valueToCompare = _cachedSettings.DurationBetweenBatteryChargePercentageUpdateInSeconds;
                    break;

                case HealthType.Brightness:
                    if (_cachedSettings.DurationBetweenScreenBrightnessPercentageUpdateInSeconds == 0 &&
                        _cachedSettings.DefaultDurationUpdateSyncInSeconds == 0)
                    {
                        return HealthUpdateStatus.Unknown;
                    }
                    valueToCompare = _cachedSettings.DurationBetweenScreenBrightnessPercentageUpdateInSeconds;
                    break;
            }

            if (valueToCompare == 0)
            {
                if (_cachedSettings.DefaultDurationUpdateSyncInSeconds == 0)
                {
                    return HealthUpdateStatus.Unknown;
                }
                else
                {
                    valueToCompare = _cachedSettings.DefaultDurationUpdateSyncInSeconds;
                }
            }

            int valueToCheck = tabletHealthDto.SecondsSinceLastUpdate + valueToCompare;
            if (valueToCheck > _healthUpdateStatusAbnormallyMin)
            {
                return HealthUpdateStatus.Abnormally;
            }
            else if (valueToCheck >= _healthUpdateStatusOverdueMin && valueToCheck <= _healthUpdateStatusOverdueMax)
            {
                return HealthUpdateStatus.Overdue;
            }
            else if (valueToCheck >= _healthUpdateStatusNormallyMin && valueToCheck <= _healthUpdateStatusNormallyMax)
            {
                return HealthUpdateStatus.Normally;
            }
            else
            {
                return HealthUpdateStatus.Unknown;
            }
        }

        private HealthValueStatus GetHealthValueStatus(TabletHealthDto tabletHealthDto)
        {
            if (!int.TryParse(tabletHealthDto.HealthValue, out int valueToCheck))
                return HealthValueStatus.Unknown;

            int goodMinThreshold, neutralMinThreshold, neutralMaxThreshold, badMinThreshold;
            switch (tabletHealthDto.HealthType)
            {
                case HealthType.Charging:
                    goodMinThreshold = _healthChargingValueStatusGoodMin;
                    neutralMinThreshold = _healthChargingValueStatusNeutralMin;
                    neutralMaxThreshold = _healthChargingValueStatusNeutralMax;
                    badMinThreshold = _healthChargingValueStatusBadMin;
                    break;
                case HealthType.Brightness:
                    goodMinThreshold = _healthBrightnessValueStatusGoodMin;
                    neutralMinThreshold = _healthBrightnessValueStatusNeutralMin;
                    neutralMaxThreshold = _healthBrightnessValueStatusNeutralMax;
                    badMinThreshold = _healthBrightnessValueStatusBadMin;
                    break;
                default:
                    return HealthValueStatus.Unknown;
            }

            if (valueToCheck > goodMinThreshold)
                return HealthValueStatus.Good;
            if (valueToCheck >= neutralMinThreshold && valueToCheck <= neutralMaxThreshold)
                return HealthValueStatus.Neutral;
            if (valueToCheck < badMinThreshold)
                return HealthValueStatus.Bad;

            return HealthValueStatus.Unknown;
        }
    }
}
