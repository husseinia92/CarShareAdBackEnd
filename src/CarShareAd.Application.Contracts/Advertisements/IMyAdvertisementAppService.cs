using System;
using Volo.Abp.Application.Services;

namespace CarShareAd.Advertisements
{
    public interface IMyAdvertisementAppService : ICrudAppService<
        AdvertisementDto,
        Guid,
        AdvertisementSearchFilterDto,
        object>
    { }
}
