using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Advertisers
{
    [Authorize(CarShareAdPermissions.Advertisers.Default)]
    public class AdvertiserAppService :
        CrudAppService<
            Advertiser, //The Book entity
            AdvertiserDto, //Used to show books
            Guid, //Primary key of the book entity
            PagedAndSortedResultRequestDto, //Used for paging/sorting
            CreateUpdateAdvertiserDto>, //Used to create/update a book
        IAdvertiserAppService //implement the IBookAppService

    {
        private readonly IRepository<Advertiser, Guid> _advertiserRepository;

        public AdvertiserAppService(IRepository<Advertiser, Guid> repository) : base(repository)
        {
            GetPolicyName = CarShareAdPermissions.Advertisers.Default;
            GetListPolicyName = CarShareAdPermissions.Advertisers.Default;
            CreatePolicyName = CarShareAdPermissions.Advertisers.Create;
            UpdatePolicyName = CarShareAdPermissions.Advertisers.Edit;
            DeletePolicyName = CarShareAdPermissions.Advertisers.Delete;
            _advertiserRepository = repository;
        }

        public async Task<List<AdvertiserDto>> GetAllActiveAsync()
        {
            var advertisersQryable = await _advertiserRepository.GetQueryableAsync();
            var advertisers = advertisersQryable.Where(s=> !s.IsDeleted).ToList();
            return ObjectMapper.Map<List<Advertiser>, List<AdvertiserDto>>(advertisers);
        }
    }
}
