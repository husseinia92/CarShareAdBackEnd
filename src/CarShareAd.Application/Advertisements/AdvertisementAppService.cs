using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Advertisements
{
    [Authorize(CarShareAdPermissions.Advertisements.Default)]
    public class AdvertisementAppService  :
        CrudAppService<
            Advertisement,
            AdvertisementDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateAdvertisementDto, UpdateAdvertisementDto>, 
        IAdvertisementAppService
    {
        private readonly IRepository<Advertisement, Guid> _repository;

        public AdvertisementAppService(IRepository<Advertisement, Guid> repository) 
            : base(repository)
        {

            _repository = repository;
        }

        [Authorize(CarShareAdPermissions.Advertisements.Default)]
        public override async Task<PagedResultDto<AdvertisementDto>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            var queryable = await _repository.WithDetailsAsync(s => s.Advertiser);
            queryable = queryable
                .OrderBy(input.Sorting ?? "Id")
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount);

            var ads = await AsyncExecuter.ToListAsync(queryable);

            var totalCount = await _repository.GetCountAsync();

            return new PagedResultDto<AdvertisementDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<Advertisement>, List<AdvertisementDto>>(ads)
            };
        }
    }
}
