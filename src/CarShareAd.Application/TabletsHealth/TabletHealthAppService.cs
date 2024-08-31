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
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;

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
        private int _healthUpdateStatusAbnormallyMinimumInSeconds;
        private int _healthChargingValueStatusGoodMinimumInSeconds;
        private int _healthChargingValueStatusNeutralMinimumInSeconds;
        private int _healthChargingValueStatusNeutralMaximumInSeconds;
        private int _healthChargingValueStatusBadMinimumInSeconds;
        private int _healthBrightnessValueStatusGoodMinimumInSeconds;
        private int _healthBrightnessValueStatusNeutralMinimumInSeconds;
        private int _healthBrightnessValueStatusNeutralMaximumInSeconds;
        private int _healthBrightnessValueStatusBadMinimumInSeconds;
        private readonly IDataFilter _dataFilter;
        private readonly ITabletSharedAppService _tabletSharedAppService;

        public TabletHealthAppService(IRepository<TabletHealth, Guid> repository, ITabletAppService tabletAppService,
            IRepository<AdvertisementSetting> advertisementSettingRepository,
            IConfiguration configuration, IDataFilter dataFilter,
            ITabletSharedAppService tabletSharedAppService)
            : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.TabletsHealth.Default;
            GetListPolicyName = CarShareAdPermissions.TabletsHealth.Default;
            _tabletAppService = tabletAppService;
            _advertisementSettingRepository = advertisementSettingRepository;
            _configuration = configuration;
            _dataFilter = dataFilter;
            _tabletSharedAppService = tabletSharedAppService;
            LoadConfigurationValues().Wait();
        }

        public override async Task<PagedResultDto<TabletHealthDto>> GetListAsync(TabletHealthSearchFilterDto input)
        {
            PagedResultDto<TabletHealthDto> healthDtos = new();
            List<Guid> tabletsByVehicle = [];

            if (input.IsFilteringByDates)
            {
                if (input.StartDate > input.EndDate)
                {
                    throw new WrongEndDateException();
                }
            }

            if (input.IsFilteringByVehicleId)
            {
                var tablets = await _tabletSharedAppService.GetTabletsByVehicleIdAsync(input.VehicleId!.Value);
                tabletsByVehicle = tablets.Select(e => e.Id).ToList();
            }

            var queryable = await Repository.GetQueryableAsync();
            var query = queryable
                .WhereIf(input.IsFilteringByHealthType, e => e.Type == (HealthType)input.HealthType)
                .WhereIf(input.IsFilteringByStartDate, e => (e.LastModificationTime.HasValue ? e.LastModificationTime : e.CreationTime) >= input.StartDate.GetValueOrDefault())
                .WhereIf(input.IsFilteringByEndDate, e => (e.LastModificationTime.HasValue ? e.LastModificationTime : e.CreationTime) <= input.EndDate.GetValueOrDefault())
                .WhereIf(input.IsFilteringByTabletId, e => e.TabletId == input.TabletId)
                .WhereIf(input.IsFilteringByVehicleId, e => tabletsByVehicle.Contains(e.TabletId))
                .OrderBy(health => input.Sorting ?? nameof(TabletHealth.CreationTime).ToLower());

            var count = await AsyncExecuter.CountAsync(input.IsAnyFilterApplied ? query : queryable);
            var healthList = await AsyncExecuter.ToListAsync(query.PageBy(input));
            healthDtos.Items = ObjectMapper.Map<List<TabletHealth>, List<TabletHealthDto>>(healthList);
            healthDtos.TotalCount = count;

            if (input != null && !string.IsNullOrWhiteSpace(input.Filter))
            {
                var tabletsByFilter = new List<TabletHealthDto>();
                var tabletSearchFilterDto = ObjectMapper.Map<TabletHealthSearchFilterDto, TabletSearchFilterDto>(input);
                tabletSearchFilterDto.Sorting = "uniqueNumber desc";
                var tabletsDto = await _tabletAppService.GetListAsync(tabletSearchFilterDto);
                var commonTabletIds = tabletsDto.Items.Select(tablet => tablet.Id)
                                    .Intersect(healthDtos.Items.Select(health => health.TabletId));
                var commonTablets = healthDtos.Items.Where(health => commonTabletIds.Contains(health.TabletId)).ToList();
                healthDtos.Items = commonTablets;
                healthDtos.TotalCount = commonTablets.Count;
            }

            foreach (var healthDto in healthDtos.Items)
            {
                using (_dataFilter.Disable<ISoftDelete>())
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
            }

            GeneralUtility utility = new();
            healthDtos.Items = await utility.OrderListAsync(healthDtos, input!.Sorting!);

            return healthDtos;
        }

        private async Task<HealthUpdateStatus> GetHealthUpdateStatusAsync(TabletHealthDto tabletHealthDto)
        {
            int secondsUpdateRound = 0;

            switch (tabletHealthDto.HealthType)
            {
                case HealthType.Charging:
                    secondsUpdateRound = _cachedSettings.DurationBetweenBatteryChargePercentageUpdateInSeconds;
                    break;

                case HealthType.Brightness:
                    secondsUpdateRound = _cachedSettings.DurationBetweenScreenBrightnessPercentageUpdateInSeconds;
                    break;
            }

            if (secondsUpdateRound == 0)
            {
                secondsUpdateRound = _cachedSettings.DefaultDurationUpdateSyncInSeconds;
            }

            DateTime nextUpdate = tabletHealthDto.RecentUpdateDate.AddSeconds(secondsUpdateRound);
            TimeSpan timeUntilNextUpdate = nextUpdate - DateTime.Now;

            if (timeUntilNextUpdate >= TimeSpan.Zero)
            {
                return HealthUpdateStatus.Normally;
            }
            else if (Math.Abs(timeUntilNextUpdate.TotalSeconds) >= _healthUpdateStatusAbnormallyMinimumInSeconds)
            {
                return HealthUpdateStatus.Abnormally;
            }
            else
            {
                return HealthUpdateStatus.Overdue;
            }
        }

        private HealthValueStatus GetHealthValueStatus(TabletHealthDto tabletHealthDto)
        {
            if (!decimal.TryParse(tabletHealthDto.HealthValue, out decimal valueToCheck))
                return HealthValueStatus.Unknown;

            int goodMinThreshold, neutralMinThreshold, neutralMaxThreshold, badMinThreshold;
            switch (tabletHealthDto.HealthType)
            {
                case HealthType.Charging:
                    goodMinThreshold = _healthChargingValueStatusGoodMinimumInSeconds;
                    neutralMinThreshold = _healthChargingValueStatusNeutralMinimumInSeconds;
                    neutralMaxThreshold = _healthChargingValueStatusNeutralMaximumInSeconds;
                    badMinThreshold = _healthChargingValueStatusBadMinimumInSeconds;
                    break;
                case HealthType.Brightness:
                    goodMinThreshold = _healthBrightnessValueStatusGoodMinimumInSeconds;
                    neutralMinThreshold = _healthBrightnessValueStatusNeutralMinimumInSeconds;
                    neutralMaxThreshold = _healthBrightnessValueStatusNeutralMaximumInSeconds;
                    badMinThreshold = _healthBrightnessValueStatusBadMinimumInSeconds;
                    break;
                default:
                    return HealthValueStatus.Unknown;
            }

            if (valueToCheck >= goodMinThreshold)
                return HealthValueStatus.Good;
            if (valueToCheck >= neutralMinThreshold && valueToCheck <= neutralMaxThreshold)
                return HealthValueStatus.Neutral;
            if (valueToCheck <= badMinThreshold)
                return HealthValueStatus.Bad;

            return HealthValueStatus.Unknown;
        }

        private async Task LoadConfigurationValues()
        {
            if (!int.TryParse(_configuration["TabletsHealth:HealthUpdateStatusAbnormallyRangeIsGreaterThan_Seconds"], out _healthUpdateStatusAbnormallyMinimumInSeconds) ||
                !int.TryParse(_configuration["TabletsHealth:HealthChargingValueStatusGoodRangeIsGreaterThan_Seconds"], out _healthChargingValueStatusGoodMinimumInSeconds) ||
                !int.TryParse(_configuration["TabletsHealth:HealthChargingValueStatusNeutralRangeWithin_Seconds"]!.Split('-')[0], out _healthChargingValueStatusNeutralMinimumInSeconds) ||
                !int.TryParse(_configuration["TabletsHealth:HealthChargingValueStatusNeutralRangeWithin_Seconds"]!.Split('-')[1], out _healthChargingValueStatusNeutralMaximumInSeconds) ||
                !int.TryParse(_configuration["TabletsHealth:HealthChargingValueStatusBadRangeIsLessThan_Seconds"], out _healthChargingValueStatusBadMinimumInSeconds) ||
                !int.TryParse(_configuration["TabletsHealth:HealthBrightnessValueStatusGoodRangeIsGreaterThan_Seconds"], out _healthBrightnessValueStatusGoodMinimumInSeconds) ||
                !int.TryParse(_configuration["TabletsHealth:HealthBrightnessValueStatusNeutralRangeWithin_Seconds"]!.Split('-')[0], out _healthBrightnessValueStatusNeutralMinimumInSeconds) ||
                !int.TryParse(_configuration["TabletsHealth:HealthBrightnessValueStatusNeutralRangeWithin_Seconds"]!.Split('-')[1], out _healthBrightnessValueStatusNeutralMaximumInSeconds) ||
                !int.TryParse(_configuration["TabletsHealth:HealthBrightnessValueStatusBadRangeIsLessThan_Seconds"], out _healthBrightnessValueStatusBadMinimumInSeconds))
            {
                throw new Exception("Failed to load tablets health configuration values");
            }

            _cachedSettings = await _advertisementSettingRepository.FirstOrDefaultAsync();
            if (_cachedSettings == null)
            {
                throw new Exception("Failed to load advertisements settings");
            }
            else
            {
                if (_cachedSettings.DefaultDurationUpdateSyncInSeconds <= 0)
                {
                    if (_cachedSettings.DurationBetweenBatteryChargePercentageUpdateInSeconds <= 0 ||
                        _cachedSettings.DurationBetweenScreenBrightnessPercentageUpdateInSeconds <= 0)
                    {
                        throw new Exception("Invalid advertisements settings values");
                    }
                }
            }
        }
    }
}
