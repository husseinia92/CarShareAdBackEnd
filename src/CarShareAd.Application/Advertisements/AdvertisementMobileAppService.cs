using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Tablets;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Volo.Abp;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CarShareAd.Advertisements
{
    [Authorize]
    [RemoteService(IsEnabled = false)]
    public class AdvertisementMobileAppService : CarShareAdAppService, IAdvertisementMobileAppService
    {
        private readonly IRepository<Advertisement, Guid> _repository;
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IBlobContainer<AdvertisementContainer> _blobContainer;
        private readonly IConfiguration _configuration;
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;
        private readonly IRepository<AdvertisementSetting, Guid> _settingsRepository;
        private readonly IBlobContainer<DefaultAdvertisementContainer> _blobDefaultContainer;

        public AdvertisementMobileAppService(IRepository<Advertisement, Guid> repository,
                                             IRepository<Tablet, Guid> tabletRepository,
                                             IBlobContainer<AdvertisementContainer> blobContainer,
                                             IConfiguration configuration,
                                             IRepository<Vehicle, Guid> vehicleRepository,
                                             IRepository<AdvertisementSetting, Guid> settingsRepository,
                                             IBlobContainer<DefaultAdvertisementContainer> blobDefaultContainer)
        {
            _repository = repository;
            _tabletRepository = tabletRepository;
            _blobContainer = blobContainer;
            _configuration = configuration;
            _vehicleRepository = vehicleRepository;
            _settingsRepository = settingsRepository;
            _blobDefaultContainer = blobDefaultContainer;
        }
        public async Task<AdvertisementMobileDto> GetAsync(Guid id, Guid tabletId)
        {
            var data = await _repository.GetAsync(id);
            var tablet = await (await _tabletRepository.GetQueryableAsync())
                             .Include(t => t.Advertisements)
                             .FirstOrDefaultAsync(t => t.Id == tabletId)
                             ?? throw new InvalidTabletIdException();
            tablet.Advertisements.AddIfNotContains(data);
            await _tabletRepository.UpdateAsync(tablet);
            return ObjectMapper.Map<Advertisement, AdvertisementMobileDto>(data);
        }
        public async Task DeleteAsync(Guid id, Guid tabletId)
        {
            var data = await _repository.GetAsync(id);
            var tablet = await (await _tabletRepository.GetQueryableAsync())
                                        .Include(t => t.Advertisements)
                                        .FirstOrDefaultAsync(t => t.Id == tabletId)
                                        ?? throw new InvalidTabletIdException();
            tablet.Advertisements.Remove(data);
            await _tabletRepository.UpdateAsync(tablet);
        }
        public async Task DeleteAllAsync(Guid tabletId)
        {
            var tablet = await (await _tabletRepository.GetQueryableAsync())
                                        .Include(t => t.Advertisements)
                                        .FirstOrDefaultAsync(t => t.Id == tabletId)
                                        ?? throw new InvalidTabletIdException();
            tablet.Advertisements.RemoveAll(tablet.Advertisements);
            await _tabletRepository.UpdateAsync(tablet);
        }
        public async Task<List<AdvertisementMobileDto>> List(GetAdvertisementListMobileDto input)
        {
            var date = DateTime.Now;
            var tablet = await (await _tabletRepository.GetQueryableAsync())
                            .Include(t => t.Advertisements)
                            .FirstOrDefaultAsync(t => t.Id == input.TabletId)
                            ?? throw new InvalidTabletIdException();
            var queryable = await _repository.GetQueryableAsync();
            var query = queryable.Where(x => x.StartDate <= date && x.EndDate >= date)
                .Where(ad => ad.IsDemo == tablet.IsDemo);
            var list = await AsyncExecuter.ToListAsync(query);
            tablet.AdvertisementsLastSyncDate = date;
            tablet.Advertisements.AddIfNotContains(list);
            await _tabletRepository.UpdateAsync(tablet);

            return ObjectMapper.Map<List<Advertisement>, List<AdvertisementMobileDto>>(list);
        }

        public async Task<DownloadResourceMobileDto> Download(Guid id, bool isCommercialAD)
        {
            if (isCommercialAD)
            {
                var advertisement = await _repository.GetAsync(id);
                var blobName = string.Concat(advertisement.Id, "_advertisement", Path.GetExtension(advertisement.FileName)).ToString();
                var stream = await _blobContainer.GetAsync(blobName);
                var ad = new DownloadResourceMobileDto()
                {
                    FileName = advertisement.FileName,
                    Base64 = ConvertStreamToBase64(stream),
                    IsVideo = advertisement.AdvertismentType == Enums.AdvertisementType.Video,
                    Success = true
                };

                return ad;
            }
            else
            {
                var settings = await _settingsRepository.GetAsync(id);
                var timeFactor = settings.LastModificationTime.HasValue ? settings.LastModificationTime.Value : settings.CreationTime;
                var blobName = string.Concat(settings.Id, "_default", timeFactor.Ticks, "AD",
                    Path.GetExtension(settings.DefaultAdvertisementFileName)).ToString();
                var stream = await _blobDefaultContainer.GetAsync(blobName);
                var ad = new DownloadResourceMobileDto()
                {
                    FileName = settings.DefaultAdvertisementFileName!,
                    Base64 = ConvertStreamToBase64(stream),
                    IsVideo = settings.DefaultAdvertisementFileType!.Contains("video"),
                    Success = true
                };

                return ad;
            }
        }

        private string ConvertStreamToBase64(Stream stream)
        {
            using var memoryStream = new MemoryStream();
            stream.CopyTo(memoryStream);
            byte[] bytes = memoryStream.ToArray();
            return Convert.ToBase64String(bytes);
        }
    }
}
