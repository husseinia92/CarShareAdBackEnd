using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Advertisements
{
    public interface IAdvertisementMobileAppService
    {
        Task<List<AdvertisementDto>> List(GetAdvertisementListMobileDto input);
        Task<DownloadAdvertisementDto> Download(Guid id);
    }
}
