using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarShareAd.Advertisements
{
    public interface IAdvertisementMobileAppService
    {
        Task<List<AdvertisementMobileDto>> List(GetAdvertisementListMobileDto input);
        Task<DownloadResourceMobileDto> Download(Guid id, bool isCommercialAD);
        Task<AdvertisementMobileDto> GetAsync(Guid id, Guid tabletId);
        Task DeleteAsync(Guid id, Guid tabletId);
        Task DeleteAllAsync(Guid tabletId);
    }
}
