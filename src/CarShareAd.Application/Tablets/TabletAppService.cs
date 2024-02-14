using CarShareAd.Permissions;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Tablets
{
    [Authorize(CarShareAdPermissions.Tablets.Default)]
    public class TabletAppService :
    CrudAppService<
        Tablet,
        TabletDto,
        Guid,
        TabletSearchFilterDto,
        UpdateTabletDto>,
    ITabletAppService
    {
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;

        public TabletAppService(IRepository<Tablet, Guid> repository,
            IRepository<Vehicle, Guid> vehicleRepository) : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Tablets.Default;
            GetListPolicyName = CarShareAdPermissions.Tablets.Default;
            UpdatePolicyName = CarShareAdPermissions.Tablets.Edit;
            DeletePolicyName = CarShareAdPermissions.Tablets.Delete;
            _vehicleRepository = vehicleRepository;
        }

        public override async Task<PagedResultDto<TabletDto>> GetListAsync(TabletSearchFilterDto input)
        {
            int.TryParse(input.Filter, out int filter);
            var queryable = await base.Repository.GetQueryableAsync();
            var query = queryable
           .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
           tablet => tablet.UniqueNumber == filter)
           .OrderByDescending(tablet => tablet.UniqueNumber)
           .PageBy(input);

            var count = await AsyncExecuter
                .CountAsync(string.IsNullOrWhiteSpace(input.Filter) ? queryable : query);
            var tablets = await AsyncExecuter.ToListAsync(query);

            var result = ObjectMapper.Map<List<Tablet>, List<TabletDto>>(tablets);
            var cts = new CancellationTokenSource();
            ParallelOptions parallelOptions = new()
            {
                MaxDegreeOfParallelism = 2,
                CancellationToken = cts.Token
            };
            await Parallel.ForEachAsync(result, parallelOptions, async (tablet, ct) =>
            {
                var vehicle = await _vehicleRepository
                   .GetAsync(Guid.Parse(tablet.DriverName));
                tablet.DriverName = vehicle.DriverName;
            });

            return new PagedResultDto<TabletDto> { Items = result, TotalCount = count };
        }
    }
}
