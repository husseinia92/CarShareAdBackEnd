using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CarShareAd.Tablets;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Advertisements
{
    [Authorize]
    [RemoteService(IsEnabled = false)]
    public class AdvertisementMobileAppService : CarShareAdAppService, IAdvertisementMobileAppService
    {
        protected readonly IRepository<Advertisement, Guid> _repository;
        protected readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IBlobContainer<AdvertisementContainer> _blobContainer;
        public AdvertisementMobileAppService(IRepository<Advertisement, Guid> repository,
                                             IRepository<Tablet, Guid> tabletRepository,
                                             IBlobContainer<AdvertisementContainer> blobContainer)
        {
            _repository = repository;
            _tabletRepository = tabletRepository;
            _blobContainer = blobContainer;
        }
        public async Task<AdvertisementMobileDto> GetAsync(Guid id)
        {
            var data = await _repository.GetAsync(id);
            return ObjectMapper.Map<Advertisement, AdvertisementMobileDto>(data);
        }
        public async Task<List<AdvertisementMobileDto>> List(GetAdvertisementListMobileDto input)
        {
            var date = DateTime.Now;
            var List = await _repository.GetListAsync(x => x.StartDate <= date && x.EndDate >= date);

            var tablet = await _tabletRepository.GetAsync(input.TabletId);
            tablet.AdvertisementsLastSyncDate = DateTime.Now;
            await _tabletRepository.UpdateAsync(tablet);

            return ObjectMapper.Map<List<Advertisement>, List<AdvertisementMobileDto>>(List);
        }

        public async Task<DownloadResourceDto> Download(Guid id)
        {
            var advertisement = await _repository.GetAsync(id);
            var blobName = string.Concat(advertisement.Id, "_advertisement", Path.GetExtension(advertisement.FileName)).ToString();
            var stream = await _blobContainer.GetAsync(blobName);
            return new DownloadResourceDto()
            {
                File = stream,
                FileName = advertisement.FileName
            };
        }
    }
}
