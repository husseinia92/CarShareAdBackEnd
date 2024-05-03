using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CarShareAd.Advertisements
{
    public interface IAdvertisementAppService : ICrudAppService<
        AdvertisementDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateAdvertisementDto, UpdateAdvertisementDto>
    {
        Task<DownloadResourceDto> DownloadResource(Guid id, string resourceType);
        Task<AdvertisementVisibilityFeaturesDto> CheckAdvertisementVisibilityFeatures(Guid id);
    }
}
