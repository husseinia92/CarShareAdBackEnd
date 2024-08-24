using CarShareAd.MongoDB.Contracts;
using CarShareAd.Permissions;
using CarShareAd.Tablets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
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
    ITabletAnalyzeUsage
    {
        private readonly IVehicleGeolocationAppService _vehicleGeolocationAppService;

        public TabletAnalyzeUsageAppService(IRepository<Tablet, Guid> repository,
            IVehicleGeolocationAppService vehicleGeolocationAppService) 
            : base(repository) 
        {
            GetPolicyName = CarShareAdPermissions.TabletsAnalyzeUsage.Default;
            GetListPolicyName = CarShareAdPermissions.TabletsAnalyzeUsage.Default;
            _vehicleGeolocationAppService = vehicleGeolocationAppService;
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
            var usageSearchFilterDto = ObjectMapper.Map<TabletAnalyzeUsageSearchFilterDto, TabletUsageInputDto>(input);
            var result = await _vehicleGeolocationAppService.GetAnalyzeUsage(usageSearchFilterDto);
            var response = result.Select(report => new TabletAnalyzeUsageDto
            {
                CheckIn = report.CheckIn,
                CheckOut = report.CheckOut,
                Date = report.Date,
                TotalOffHours = report.TotalOffHours,
                TotalOnHours = report.TotalOnHours,
                TotalOffMinutes = report.TotalOffMinutes,
                TotalOnMinutes = report.TotalOnMinutes
            }).ToList();
            IReadOnlyList<TabletAnalyzeUsageDto> readonlyResponse = response.AsReadOnly();
            int pageIndex = input.SkipCount;
            int pageSize = input.MaxResultCount;
            var list = new PagedResultDto<TabletAnalyzeUsageDto>()
            {
                Items = readonlyResponse.Skip(pageIndex).Take(pageSize).ToList(),
                TotalCount = readonlyResponse.Count
            };

            return list;
        }
    }
}
