using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Tablets;
using CarShareAd.VehicleGeolocations;
using CarShareAd.Vehicles;
using CarShareAd.Weather;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SharpCompress.Compressors.Xz;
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
        private readonly IRepository<VehicleGeolocation, Guid> _vehicleGeolocationRepository;
        private readonly IWeatherAppService _weatherAppService;
        private static readonly Guid WeatherId = new Guid("905271C9-9786-47FD-94D6-C5ED669338F2");

        public AdvertisementMobileAppService(IRepository<Advertisement, Guid> repository,
                                             IRepository<Tablet, Guid> tabletRepository,
                                             IBlobContainer<AdvertisementContainer> blobContainer,
                                             IConfiguration configuration,
                                             IRepository<Vehicle, Guid> vehicleRepository,
                                             IRepository<AdvertisementSetting, Guid> settingsRepository,
                                             IBlobContainer<DefaultAdvertisementContainer> blobDefaultContainer,
                                             IRepository<VehicleGeolocation, Guid> vehicleGeolocationRepository,
                                             IWeatherAppService weatherAppService)
        {
            _repository = repository;
            _tabletRepository = tabletRepository;
            _blobContainer = blobContainer;
            _configuration = configuration;
            _vehicleRepository = vehicleRepository;
            _settingsRepository = settingsRepository;
            _blobDefaultContainer = blobDefaultContainer;
            _vehicleGeolocationRepository = vehicleGeolocationRepository;
            _weatherAppService = weatherAppService;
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

            var advertisementsMobileDto = ObjectMapper.Map<List<Advertisement>, List<AdvertisementMobileDto>>(list);

            // Adding default advertisement
            var setting = await _settingsRepository.FirstOrDefaultAsync();
            if (setting != null && !string.IsNullOrWhiteSpace(setting.DefaultAdvertisementFileName)
                && !string.IsNullOrWhiteSpace(setting.DefaultAdvertisementFileType))
            {
                advertisementsMobileDto.Add(new AdvertisementMobileDto()
                {
                    AdvertismentType = setting.DefaultAdvertisementFileType.ToLower().Contains("image")
                    ? Enums.AdvertisementType.Image : Enums.AdvertisementType.Video,
                    Duration = Convert.ToInt32(_configuration["WeatherAPI:DisplayTime"]),
                    EnableExternalResourceURL = false,
                    EnableLeadForm = false,
                    EnableVoucher = false,
                    Id = setting.Id,
                    Name = setting.DefaultAdvertisementFileName,
                    VideoVolumePerAdvertisement = 5
                });
            }

            // Adding weather information
            advertisementsMobileDto.Add(new AdvertisementMobileDto()
            {
                AdvertismentType = Enums.AdvertisementType.Image,
                Duration = Convert.ToInt32(_configuration["WeatherAPI:DisplayTime"]),
                EnableExternalResourceURL = false,
                EnableLeadForm = false,
                EnableVoucher = false,
                Id = WeatherId,
                Name = "Weather",
                VideoVolumePerAdvertisement = 0
            });

            return advertisementsMobileDto;
        }

        public async Task<DownloadResourceMobileDto> Download(Guid id, bool isCommercialAD)
        {
            if (id == WeatherId)
            {
                return await GetWeatherAdAsync();
            }

            var setting = isCommercialAD ? await _settingsRepository.FirstOrDefaultAsync() : null;
            if (isCommercialAD && setting != null && setting.Id == id)
            {
                isCommercialAD = false;
            }

            return isCommercialAD ? await GetCommercialAdAsync(id) : await GetDefaultAdAsync(setting);
        }

        private async Task<DownloadResourceMobileDto> GetWeatherAdAsync()
        {
            var weather = await _weatherAppService.Current("jordan");
            return weather != null && !string.IsNullOrWhiteSpace(weather.base64Image)
                ? CreateAdDto("Weather", weather.base64Image, false)
                : default!;
        }

        private async Task<DownloadResourceMobileDto> GetCommercialAdAsync(Guid id)
        {
            var advertisement = await _repository.GetAsync(id);
            var blobName = $"{advertisement.Id}_advertisement{Path.GetExtension(advertisement.FileName)}";
            var stream = await _blobContainer.GetAsync(blobName);

            return CreateAdDto(advertisement.FileName, ConvertStreamToBase64(stream),
                advertisement.AdvertismentType == Enums.AdvertisementType.Video);
        }

        private async Task<DownloadResourceMobileDto> GetDefaultAdAsync(AdvertisementSetting? setting)
        {
            setting ??= await _settingsRepository.FirstOrDefaultAsync();
            if (setting == null)
            {
                return default!;
            }

            var blobName = $"{setting.Id}_DefaultAD{Path.GetExtension(setting.DefaultAdvertisementFileName)}";
            var stream = await _blobDefaultContainer.GetAsync(blobName);

            return CreateAdDto(setting.DefaultAdvertisementFileName!, ConvertStreamToBase64(stream),
                setting.DefaultAdvertisementFileType!.Contains("video"));
        }

        private DownloadResourceMobileDto CreateAdDto(string fileName, string base64, bool isVideo) => new()
        {
            FileName = fileName,
            Base64 = base64,
            IsVideo = isVideo,
            Success = true
        };

        private string ConvertStreamToBase64(Stream stream)
        {
            using var memoryStream = new MemoryStream();
            stream.CopyTo(memoryStream);
            byte[] bytes = memoryStream.ToArray();
            return Convert.ToBase64String(bytes);
        }
    }
}
