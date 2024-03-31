using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using System.IO;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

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
        private readonly IBlobContainer<AdvertisementContainer> _blobContainer;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        
        private readonly IRepository<Advertisement, Guid> _repository;

        public AdvertisementAppService(IRepository<Advertisement, Guid> repository, IBlobContainer<AdvertisementContainer> blobContainer, IUnitOfWorkManager unitOfWorkManager)
            : base(repository)
        {
            _blobContainer = blobContainer;
            _unitOfWorkManager = unitOfWorkManager;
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

        [AllowAnonymous]
        public async Task<DownloadAdvertisementDto> DownloadVoucher(Guid id)
        {
            using (var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
            {
                var advertisement = await Repository.GetAsync(id);
                var blobName = string.Concat(advertisement.Id, "_voucher", Path.GetExtension(advertisement.VoucherFileName)).ToString();
                var stream = await _blobContainer.GetAsync(blobName);
                return new DownloadAdvertisementDto()
                {
                    File = stream,
                    FileName = advertisement.FileName
                };
            }     
        }

        public Task<Guid> GetAdvertiserIdByAdvertisementId(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
