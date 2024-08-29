using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace CarShareAd.Advertisements
{
    public interface IAdvertisementAppService : ICrudAppService<
        AdvertisementDto,
        Guid,
        AdvertisementSearchFilterDto,
        CreateAdvertisementDto, UpdateAdvertisementDto>
    {
        Task<DownloadResourceDto> DownloadResource(Guid id, string resourceType);
        Task<AdvertisementVisibilityFeaturesDto> CheckAdvertisementVisibilityFeatures(Guid id);
        Task<List<AdvertisementDto>> GetAllAdvertisementsIncludingDeletedAsync(Guid? advertiserId);
        Task<List<AdvertisementDto>> GetDashboardAdvertisements(Guid? advertiserId);
    }
}
