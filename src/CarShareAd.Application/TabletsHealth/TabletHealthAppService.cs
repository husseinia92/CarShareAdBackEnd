using System;
using System.Threading.Tasks;
using CarShareAd.Permissions;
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

        public TabletHealthAppService(IRepository<TabletHealth, Guid> repository)
            : base(repository)
        {
            _repository = repository;
            GetPolicyName = CarShareAdPermissions.TabletsHealth.Default;
            GetListPolicyName = CarShareAdPermissions.TabletsHealth.Default;
        }

        public override Task<PagedResultDto<TabletHealthDto>> GetListAsync(TabletHealthSearchFilterDto input)
        {
            return base.GetListAsync(input);
        }
    }
}
