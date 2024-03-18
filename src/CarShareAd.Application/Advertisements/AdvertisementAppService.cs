using CarShareAd.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.IO;
using System.Threading.Tasks;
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
            CreateAdvertisementDto>, 
        IAdvertisementAppService
    {
        private readonly IBlobContainer<AdvertisementContainer> _blobContainer;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        public AdvertisementAppService(IRepository<Advertisement, Guid> repository, IBlobContainer<AdvertisementContainer> blobContainer, IUnitOfWorkManager unitOfWorkManager)
            : base(repository)
        {
            _blobContainer = blobContainer;
            _unitOfWorkManager = unitOfWorkManager;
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
    }
}
