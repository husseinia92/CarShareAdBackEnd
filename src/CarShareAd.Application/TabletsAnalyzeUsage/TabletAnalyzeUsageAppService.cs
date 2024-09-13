using CarShareAd.AdvertisementLeads;
using CarShareAd.Enums;
using CarShareAd.MongoDB.Contracts;
using CarShareAd.Permissions;
using CarShareAd.Tablets;
using CarShareAd.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.TabletsAnalyzeUsage
{
    [Authorize(CarShareAdPermissions.TabletsAnalyzeUsage.Default)]
    public class TabletAnalyzeUsageAppService :
    CrudAppService<
        Tablet,
        TabletAnalyzeUsageDto,
        Guid,
        TabletAnalyzeUsageSearchFilterDto,
        object>,
    ITabletAnalyzeUsageAppService
    {
        private readonly IConfiguration _configuration;
        private readonly IVehicleGeolocationAppService _vehicleGeolocationAppService;
        private double _analyzeUsageGoodMinimumHours;
        private double _analyzeUsageBadMinimumHours;

        public TabletAnalyzeUsageAppService(IRepository<Tablet, Guid> repository,
            IVehicleGeolocationAppService vehicleGeolocationAppService,
            IConfiguration configuration) 
            : base(repository) 
        {
            GetPolicyName = CarShareAdPermissions.TabletsAnalyzeUsage.Default;
            GetListPolicyName = CarShareAdPermissions.TabletsAnalyzeUsage.Default;
            _vehicleGeolocationAppService = vehicleGeolocationAppService;
            _configuration = configuration;
            LoadConfigurationValues().Wait();
        }

        [Authorize(CarShareAdPermissions.TabletsAnalyzeUsage.Default)]
        public override async Task<PagedResultDto<TabletAnalyzeUsageDto>> GetListAsync(TabletAnalyzeUsageSearchFilterDto input)
        {
            if (!Guid.TryParse(input.TabletId, out Guid tabletId))
            {
                throw new InvalidTabletIdException();
            }

            var tablet = await (await Repository.GetQueryableAsync())
                .FirstOrDefaultAsync(t => t.Id == tabletId)
                ?? throw new InvalidTabletIdException();

            if (input.IsFilteringByStartDate)
            {
                if (input.StartDate!.Value.Date < tablet.CreationTime.Date)
                {
                    throw new StartDateMustNotBeforeCreationDateException(tablet.CreationTime.ToShortDateString(),
                        input.StartDate.Value.ToShortDateString());
                }

                if (input.IsFilteringByEndDate)
                {
                    if (input.StartDate > input.EndDate)
                    {
                        throw new WrongEndDateException();
                    }
                }
            }
            else if (input.IsFilteringByEndDate)
            {
                throw new StartDateRequiredException();
            }

            if (input.IsFilteringByEndDate && input.EndDate > DateTime.Now.Date.AddDays(1).AddTicks(-1))
            {
                throw new EndDateMustNotGreaterThanCurrentDateException(DateTime.Now.Date.ToShortDateString(),
                    input.EndDate.Value.ToShortDateString());
            }

            if (input.IsFilteringByStartDate && input.IsFilteringByEndDate 
                && input.StartDate.GetValueOrDefault().Date == input.EndDate.GetValueOrDefault().Date) 
            {
                input.EndDate = input.EndDate.GetValueOrDefault().Date.AddDays(1).AddTicks(-1);
            }

            GeneralUtility utility = new();
            var usageSearchFilterDto = ObjectMapper.Map<TabletAnalyzeUsageSearchFilterDto, TabletUsageInputDto>(input);
            var result = await _vehicleGeolocationAppService.GetAnalyzeUsage(usageSearchFilterDto);
            var response = result.Select(report => new TabletAnalyzeUsageDto
            {
                TabletUniqueNumber = tablet.UniqueNumber,
                CheckIn = report.CheckIn != DateTime.MinValue ? report.CheckIn.ToLocalTime() : DateTime.MinValue,
                CheckOut = report.CheckOut != DateTime.MinValue ? report.CheckOut.ToLocalTime() : DateTime.MinValue,
                Date = report.Date != DateTime.MinValue ? report.Date.ToLocalTime() : DateTime.MinValue,
                TotalOffHours = report.TotalOffHours,
                TotalOnHours = report.TotalOnHours,
                TotalOffMinutes = report.TotalOffMinutes,
                TotalOnMinutes = report.TotalOnMinutes,
                TabletOperationStatus = GetTabletOperationStatus(report),
                TotalDistance = report.TotalDistance,
                Periods = report.Periods.Select(period => new UsagePeriodDto
                {
                    StartTime = period.StartTime != DateTime.MinValue ? period.StartTime.ToLocalTime() : DateTime.MinValue,
                    EndTime = period.EndTime != DateTime.MinValue ? period.EndTime.ToLocalTime() : DateTime.MinValue,
                    IsOn = period.IsOn                   
                }).ToList()
            }).ToList();
            IReadOnlyList<TabletAnalyzeUsageDto> readonlyResponse = response.AsReadOnly();
            int pageIndex = input.SkipCount;
            int pageSize = input.MaxResultCount;
            var list = new PagedResultDto<TabletAnalyzeUsageDto>()
            {
                Items = readonlyResponse.Skip(pageIndex).Take(pageSize).ToList(),
                TotalCount = readonlyResponse.Count
            };

            list.Items = await utility.OrderListAsync(list, input!.Sorting!);

            if (list.Items.Count > 0)
            {
                if (list.Items.FirstOrDefault()!.Date == DateTime.MinValue)
                {
                    return new PagedResultDto<TabletAnalyzeUsageDto>();
                }
            }

            return list;
        }

        private TabletOperationStatus GetTabletOperationStatus(DailyUsageReport report)
        {
            if (report.TotalOnHours >= _analyzeUsageGoodMinimumHours)
                return TabletOperationStatus.Good;
            else if (report.TotalOnHours < _analyzeUsageBadMinimumHours)
                return TabletOperationStatus.Bad;
            else 
                return TabletOperationStatus.Neutral;
        }

        private async Task LoadConfigurationValues()
        {
            if (!double.TryParse(_configuration["TabletAnalyzeUsage:GoodMinimumHours"], out _analyzeUsageGoodMinimumHours) ||
                !double.TryParse(_configuration["TabletAnalyzeUsage:BadMinimumHours"], out _analyzeUsageBadMinimumHours))
            {
                throw new Exception("Failed to load tablets analyze usage configuration values");
            }
        }
    }
}
