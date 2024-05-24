using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarShareAd.AdvertisementLeads;
using CarShareAd.Enums;
using CarShareAd.Permissions;
using CarShareAd.Tablets;
using CarShareAd.Utilities;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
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
        private readonly IRepository<TabletHealth, Guid> _repository;
        private readonly ITabletAppService _tabletAppService;

        public TabletHealthAppService(IRepository<TabletHealth, Guid> repository, ITabletAppService tabletAppService)
            : base(repository)
        {
            _repository = repository;
            GetPolicyName = CarShareAdPermissions.TabletsHealth.Default;
            GetListPolicyName = CarShareAdPermissions.TabletsHealth.Default;
            _tabletAppService = tabletAppService;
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
                .WhereIf(!string.IsNullOrWhiteSpace(input.HealthValue), e => e.Value.ToLower().Contains(input.HealthValue!.Trim().ToLower()))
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

            }

            GeneralUtility utility = new();
            healthDtos.Items = await utility.OrderListAsync(healthDtos, input.Sorting!);

            return healthDtos;
        }
    }
}
