using System;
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
    }
}
