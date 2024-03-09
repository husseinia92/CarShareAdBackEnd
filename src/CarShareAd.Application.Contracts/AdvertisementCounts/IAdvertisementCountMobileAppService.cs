using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.AdvertisementCounts
{
    public interface IAdvertisementCountMobileAppService
    {
        Task UpdateAdvertisementCount(List<UpdateAdvertisementCountDto> input);
    }
}
