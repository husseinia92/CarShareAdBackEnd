using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Advertisements
{
    public interface IAdvertisementMobileAppService
    {
        Task<List<AdvertisementMobileDto>> List(GetAdvertisementListMobileDto input);
        Task<DownloadResourceDto> Download(Guid id);
    }
}
