using CarShareAd.LockModeFailedTrials;
using CarShareAd.Permissions;
using CarShareAd.Tablets;
using CarShareAd.Utilities;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.TabletsLockMode
{
    [Authorize(CarShareAdPermissions.BlockedUnlockModeTablets.Default)]
    public class TabletLockModeAppService :
       CrudAppService<
           LockModeFailedTrial,
           TabletsUnlockModeBlockedDto,
           Guid,
           TabletsUnlockModeBlockSearchFilterDto,
           object>,
       ITabletLockModeAppService
    {
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IRepository<LockModeFailedTrial, Guid> _lockModeFailedTrialRepository;
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;
        private readonly IConfiguration _configuration;
        private readonly ITabletAppService _tabletAppService;
        
        public TabletLockModeAppService(IRepository<Tablet, Guid> tabletRepository, IRepository<LockModeFailedTrial, Guid> lockModeFailedTrialRepository,
                                      IRepository<Vehicle, Guid> vehicleRepository, IConfiguration configuration, ITabletAppService tabletAppService)
            : base(lockModeFailedTrialRepository)
        {
            GetPolicyName = CarShareAdPermissions.BlockedUnlockModeTablets.Default;
            GetListPolicyName = CarShareAdPermissions.BlockedUnlockModeTablets.Default;
            DeletePolicyName = CarShareAdPermissions.BlockedUnlockModeTablets.UnblockUnlockModeTablet;
            _tabletRepository = tabletRepository;
            _lockModeFailedTrialRepository = lockModeFailedTrialRepository;
            _vehicleRepository = vehicleRepository;
            _configuration = configuration;
            _tabletAppService = tabletAppService;
        }

        [Authorize(CarShareAdPermissions.BlockedUnlockModeTablets.Default)]
        public override async Task<PagedResultDto<TabletsUnlockModeBlockedDto>> GetListAsync(TabletsUnlockModeBlockSearchFilterDto input)
        {
            PagedResultDto<TabletsUnlockModeBlockedDto> blockedTabletsDtos = new();
            int.TryParse(_configuration["TabletsLockMode:PeriodToCheckForFailedTrialsInDays"],
               out int periodToCheckForFailedTrialsInDays);
            if (periodToCheckForFailedTrialsInDays <= 0) periodToCheckForFailedTrialsInDays = 30;
            int.TryParse(_configuration["TabletsLockMode:BlockAfterFailedTrialsCount"],
                out int blockAfterFailedTrialsCount);
            if (blockAfterFailedTrialsCount <= 0) blockAfterFailedTrialsCount = 2;

            var queryable = await _lockModeFailedTrialRepository.GetQueryableAsync();
            var query = queryable
                .WhereIf(input.IsFilteringByStartDate, e => e.CreationTime >= input.StartDate.GetValueOrDefault())
                .WhereIf(input.IsFilteringByEndDate, e => e.CreationTime <= input.EndDate.GetValueOrDefault())
                .Where(e => e.CreationTime >= DateTime.Now.AddDays(-periodToCheckForFailedTrialsInDays))
                .OrderBy(e => input.Sorting ?? nameof(LockModeFailedTrial.CreationTime).ToLower());
            var queryResult = query.ToList();
            var blockedTabletsQuery = queryResult
                .GroupBy(e => e.TabletId)
                .Where(e => e.Count() >= blockAfterFailedTrialsCount)
                .Select(e => e.First())
                .Distinct();
            int pageIndex = input.SkipCount;
            int pageSize = input.MaxResultCount;
            var pagedBlockedTablets = blockedTabletsQuery.Skip(pageIndex).Take(pageSize);
            var blockedTablets = pagedBlockedTablets.ToList();
            blockedTabletsDtos.Items = ObjectMapper.Map<List<LockModeFailedTrial>, List<TabletsUnlockModeBlockedDto>>(blockedTablets);
            blockedTabletsDtos.TotalCount = blockedTabletsQuery.Count();

            if (input != null && !string.IsNullOrWhiteSpace(input.Filter))
            {
                var tabletSearchFilterDto = ObjectMapper.Map<TabletsUnlockModeBlockSearchFilterDto, TabletSearchFilterDto>(input);
                tabletSearchFilterDto.Sorting = "uniqueNumber desc";
                var tabletsDto = await _tabletAppService.GetListAsync(tabletSearchFilterDto);
                var commonTabletIds = tabletsDto.Items.Select(tablet => tablet.Id)
                                    .Intersect(blockedTabletsDtos.Items.Select(e => e.TabletId));
                var commonTablets = blockedTabletsDtos.Items.Where(e => commonTabletIds.Contains(e.TabletId)).ToList();
                blockedTabletsDtos.Items = commonTablets;
                blockedTabletsDtos.TotalCount = commonTablets.Count;
            }

            var cts = new CancellationTokenSource();
            ParallelOptions parallelOptions = new()
            {
                MaxDegreeOfParallelism = 1,
                CancellationToken = cts.Token
            };

            await Parallel.ForEachAsync(blockedTablets, parallelOptions, async (blockedTablet, ct) =>
            {
                Tablet tablet = await _tabletRepository.GetAsync(blockedTablet.TabletId, cancellationToken: ct);
                Vehicle vehicle = await _vehicleRepository.GetAsync(tablet.VehicleId, cancellationToken: ct);
                var tabletBlockingDateQuery = queryable.Where(e => e.TabletId == blockedTablet.TabletId
                    && e.CreationTime >= DateTime.Now.AddDays(-periodToCheckForFailedTrialsInDays))
                    .OrderByDescending(e => e.CreationTime);
                DateTime tabletBlockingDate = (await AsyncExecuter.ToListAsync(tabletBlockingDateQuery, ct)).FirstOrDefault()!.CreationTime;
                var matchingBlockedTabletDto = blockedTabletsDtos.Items.FirstOrDefault(e => e.Id == blockedTablet.Id);
                if (matchingBlockedTabletDto != null)
                {
                    matchingBlockedTabletDto.DriverName = vehicle.DriverName;
                    matchingBlockedTabletDto.DriverPhoneNumber = vehicle.DriverPhoneNumber;
                    matchingBlockedTabletDto.TabletUniqueNumber = tablet.UniqueNumber;
                    matchingBlockedTabletDto.VehicleUniqueNumber = vehicle.UniqueNumber;
                    matchingBlockedTabletDto.BlockDate = tabletBlockingDate;
                }
            });

            GeneralUtility utility = new();
            blockedTabletsDtos.Items = await utility.OrderListAsync(blockedTabletsDtos, input!.Sorting!);

            return blockedTabletsDtos;
        }

        [Authorize(CarShareAdPermissions.BlockedUnlockModeTablets.UnblockUnlockModeTablet)]
        public override async Task DeleteAsync(Guid id)
        {
            int.TryParse(_configuration["TabletsLockMode:PeriodToCheckForFailedTrialsInDays"],
              out int periodToCheckForFailedTrialsInDays);
            if (periodToCheckForFailedTrialsInDays <= 0) periodToCheckForFailedTrialsInDays = 30;
            var queryable = await _lockModeFailedTrialRepository.GetQueryableAsync();
            var lockModeFailedTrial = await _lockModeFailedTrialRepository.GetAsync(id);
            var query = queryable.Where(e => e.TabletId == lockModeFailedTrial.TabletId 
                && e.CreationTime >= DateTime.Now.AddDays(-periodToCheckForFailedTrialsInDays));
            var failedTrials = await AsyncExecuter.ToListAsync(query);
            await _lockModeFailedTrialRepository.DeleteManyAsync(failedTrials);
        }
    }
}
