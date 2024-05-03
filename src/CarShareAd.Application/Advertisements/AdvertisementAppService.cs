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
using CarShareAd.Advertisers;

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
        private readonly IBlobContainer<AdvertisementContainer> _blobAdvertisementContainer;
        private readonly IBlobContainer<AdvertiserContainer> _blobAdvertiserContainer;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<Advertisement, Guid> _advertisementRepository;
        private readonly IRepository<Advertiser, Guid> _advertiserRepository;

        public AdvertisementAppService(IRepository<Advertisement, Guid> advertisementRepository,
            IBlobContainer<AdvertisementContainer> blobAdvertisementContainer,
            IUnitOfWorkManager unitOfWorkManager,
            IBlobContainer<AdvertiserContainer> blobAdvertiserContainer,
            IRepository<Advertiser, Guid> advertiserRepository)  
            : base(advertisementRepository)
        {
            _blobAdvertisementContainer = blobAdvertisementContainer;
            _unitOfWorkManager = unitOfWorkManager;
            _advertisementRepository = advertisementRepository;
            _blobAdvertiserContainer = blobAdvertiserContainer;
            _advertiserRepository = advertiserRepository;
        }

        [Authorize(CarShareAdPermissions.Advertisements.Default)]
        public override async Task<PagedResultDto<AdvertisementDto>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            var queryable = await _advertisementRepository.WithDetailsAsync(s => s.Advertiser);
            queryable = queryable
                .OrderBy("CreationTime desc")
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount);

            var ads = await AsyncExecuter.ToListAsync(queryable);

            var totalCount = await _advertisementRepository.GetCountAsync();

            return new PagedResultDto<AdvertisementDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<Advertisement>, List<AdvertisementDto>>(ads)
            };
        }

        [AllowAnonymous]
        public async Task<DownloadResourceDto> DownloadResource(Guid id, string resourceType)
        {
            using var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
            var advertisement = await Repository.GetAsync(id);
            string fileName = string.Empty;
            string identifier = string.Empty;
            Stream stream = new MemoryStream();

            switch (resourceType)
            {
                case "_voucher":
                    fileName = advertisement.VoucherFileName;
                    identifier = advertisement.Id.ToString();
                    break;
                case "_logo":
                    var advertiser = await _advertiserRepository.GetAsync(advertisement.AdvertiserId);
                    fileName = advertiser.LogoFileName;
                    identifier = advertiser.Id.ToString();
                    break;
                default:
                    break;
            }

            var blobName = $"{identifier}{resourceType}{Path.GetExtension(fileName)}";

            try
            {
                if (resourceType == "_voucher")
                {
                    stream = await _blobAdvertisementContainer.GetAsync(blobName);
                }
                else if (resourceType == "_logo")
                {
                    stream = await _blobAdvertiserContainer.GetAsync(blobName);
                }

                return new DownloadResourceDto
                {
                    File = stream,
                    FileName = fileName,
                    Success = true
                };
            }
            catch (Exception ex)
            {
                return new DownloadResourceDto() {
                    Success = false
                };
            }
        }

        [AllowAnonymous]
        public async Task<AdvertisementVisibilityFeaturesDto> CheckAdvertisementVisibilityFeatures(Guid id)
        {
            try
            {
                var advertisement = await _advertisementRepository.GetAsync(e => e.Id == id);
                if (advertisement == null)
                {
                    return new AdvertisementVisibilityFeaturesDto();
                }

                return new AdvertisementVisibilityFeaturesDto()
                {
                    IsLeadFormEnabled = advertisement.EnableLeadForm,
                    IsVoucherEnabled = advertisement.EnableVoucher
                };
            }
            catch (Exception)
            {
                return new AdvertisementVisibilityFeaturesDto();
            }
        }
    }
}
