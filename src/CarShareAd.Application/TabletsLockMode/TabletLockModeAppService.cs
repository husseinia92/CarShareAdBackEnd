using CarShareAd.LockModeFailedTrials;
using CarShareAd.Tablets;
using CarShareAd.Utilities;
using CarShareAd.Vehicles;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.TabletsLockMode
{
    public class TabletLockModeAppService : CarShareAdAppService, ITabletLockModeAppService
    {
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IRepository<LockModeFailedTrial, Guid> _lockModeFailedTrialRepository;
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;
        private readonly IConfiguration _configuration;
        private readonly ITabletAppService _tabletAppService;

        public TabletLockModeAppService(IRepository<Tablet, Guid> tabletRepository, IRepository<LockModeFailedTrial, Guid> lockModeFailedTrialRepository,
                                      IRepository<Vehicle, Guid> vehicleRepository, IConfiguration configuration, ITabletAppService tabletAppService)
        {
            _tabletRepository = tabletRepository;
            _lockModeFailedTrialRepository = lockModeFailedTrialRepository;
            _vehicleRepository = vehicleRepository;
            _configuration = configuration;
            _tabletAppService = tabletAppService;
        }

        public async Task<PagedResultDto<TabletsUnlockModeBlockedDto>> GetBlockedUnlockModeTabletsListAsync(TabletsUnlockModeBlockSearchFilterDto input)
        {
            PagedResultDto<TabletsUnlockModeBlockedDto> blockedTabletsDtos = new();
            List<TabletsUnlockModeBlockedDto> blockedTabletsList = [];
            int.TryParse(_configuration["TabletsLockMode:PeriodToCheckForFailedTrialsInDays"],
               out int periodToCheckForFailedTrialsInDays);
            if (periodToCheckForFailedTrialsInDays <= 0) periodToCheckForFailedTrialsInDays = 30;

            var queryable = await _lockModeFailedTrialRepository.GetQueryableAsync();
            var query = queryable
                .WhereIf(input.IsFilteringByStartDate, e => e.CreationTime >= input.StartDate.GetValueOrDefault())
                .WhereIf(input.IsFilteringByEndDate, e => e.CreationTime <= input.EndDate.GetValueOrDefault())
                .Where(e => e.CreationTime >= DateTime.Now.AddDays(-periodToCheckForFailedTrialsInDays))
                .OrderBy(e => input.Sorting ?? nameof(LockModeFailedTrial.CreationTime).ToLower());

            var count = await AsyncExecuter
               .CountAsync(input.IsAnyFilterApplied ? query : queryable);
            var blockedTablets = await AsyncExecuter.ToListAsync(query.PageBy(input));
            blockedTabletsDtos.Items = ObjectMapper.Map<List<LockModeFailedTrial>, List<TabletsUnlockModeBlockedDto>>(blockedTablets);
            blockedTabletsDtos.TotalCount = count;

            if (input != null && !string.IsNullOrWhiteSpace(input.Filter))
            {
                var blockedTabletsByFilter = new List<TabletsUnlockModeBlockedDto>();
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
                Tablet tablet = await _tabletRepository.GetAsync(blockedTablet.TabletId);
                Vehicle vehicle = await _vehicleRepository.GetAsync(tablet.VehicleId);
                var tabletBlockingDateQuery = queryable.Where(e => e.TabletId == blockedTablet.TabletId 
                    && e.CreationTime >= DateTime.Now.AddDays(-periodToCheckForFailedTrialsInDays))
                    .OrderByDescending(e => e.CreationTime);
                DateTime tabletBlockingDate = (await AsyncExecuter.ToListAsync(tabletBlockingDateQuery, ct)).FirstOrDefault()!.CreationTime;
                blockedTabletsList.Add(new TabletsUnlockModeBlockedDto() { 
                    BlockDate = tabletBlockingDate,
                    DriverName = vehicle.DriverName,
                    DriverPhoneNumber = vehicle.DriverPhoneNumber,
                    TabletUniqueNumber = tablet.UniqueNumber,
                    VehicleUniqueNumber = vehicle.UniqueNumber
                });
            });

            GeneralUtility utility = new();
            blockedTabletsDtos.Items = await utility.OrderListAsync(blockedTabletsDtos, input!.Sorting!);

            return blockedTabletsDtos;
        }

        public async Task<bool> UnblockUnlockModeTabletAsync(UnblockUnlockModeTabletDto input)
        {
            int.TryParse(_configuration["TabletsLockMode:PeriodToCheckForFailedTrialsInDays"],
               out int periodToCheckForFailedTrialsInDays);
            if (periodToCheckForFailedTrialsInDays <= 0) periodToCheckForFailedTrialsInDays = 30;
            var queryable = await _lockModeFailedTrialRepository.GetQueryableAsync();
            var query = queryable.Where(e => e.TabletId == input.TabletId && e.CreationTime >= DateTime.Now.AddDays(-periodToCheckForFailedTrialsInDays));
            var blockedTablets = await AsyncExecuter.ToListAsync(query);
            await _lockModeFailedTrialRepository.DeleteManyAsync(blockedTablets);

            return true;
        }
    }
}
