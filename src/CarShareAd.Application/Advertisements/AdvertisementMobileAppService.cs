using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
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
        protected readonly IRepository<Advertisement, Guid> _repository;
        protected readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IBlobContainer<AdvertisementContainer> _blobContainer;
        private readonly IConfiguration _configuration;
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;

        public AdvertisementMobileAppService(IRepository<Advertisement, Guid> repository,
                                             IRepository<Tablet, Guid> tabletRepository,
                                             IBlobContainer<AdvertisementContainer> blobContainer,
                                             IConfiguration configuration,
                                             IRepository<Vehicle, Guid> vehicleRepository)
        {
            _repository = repository;
            _tabletRepository = tabletRepository;
            _blobContainer = blobContainer;
            _configuration = configuration;
            _vehicleRepository = vehicleRepository;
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
        public async Task<List<AdvertisementMobileDto>> List(GetAdvertisementListMobileDto input)
        {
            var date = DateTime.Now;
            var list = await (await _repository.GetQueryableAsync())
                .Where(x => x.StartDate <= date && x.EndDate >= date)
                .Include(ad => ad.Advertiser) 
                .ToListAsync();
            var tablet = await (await _tabletRepository.GetQueryableAsync())
                 .Include(t => t.Advertisements)
                 .FirstOrDefaultAsync(t => t.Id == input.TabletId)
                    ?? throw new InvalidTabletIdException();

            var vehicle = await _vehicleRepository.GetAsync(tablet.VehicleId);
            var demoVehicles = new List<int>();
            var vehicleNumbers = _configuration["Demo:VehiclesUniqueNumbers"];
            var demoAdvertiser = _configuration["Demo:AdvertiserCommercialNumber"];

            if (!string.IsNullOrWhiteSpace(vehicleNumbers))
            {
                demoVehicles = vehicleNumbers
                     .Split(',')
                     .Select(int.Parse)
                     .ToList();
            }

            if (!string.IsNullOrWhiteSpace(demoAdvertiser))
            {
                if (demoVehicles.Contains(vehicle.UniqueNumber)) // Demo tablet
                {
                    list = list.Where(e => e.Advertiser.CommercialNumber == demoAdvertiser).ToList();
                }
                else
                {
                    // Real tablet
                    list.RemoveAll(e => e.Advertiser.CommercialNumber == demoAdvertiser);
                }
            }

            tablet.AdvertisementsLastSyncDate = date;
            tablet.Advertisements.AddIfNotContains(list);
            await _tabletRepository.UpdateAsync(tablet);

            return ObjectMapper.Map<List<Advertisement>, List<AdvertisementMobileDto>>(list);
        }

        public async Task<DownloadResourceMobileDto> Download(Guid id)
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

        private string ConvertStreamToBase64(Stream stream)
        {
            using var memoryStream = new MemoryStream();
            stream.CopyTo(memoryStream);
            byte[] bytes = memoryStream.ToArray();
            return Convert.ToBase64String(bytes);
        }
    }
}
