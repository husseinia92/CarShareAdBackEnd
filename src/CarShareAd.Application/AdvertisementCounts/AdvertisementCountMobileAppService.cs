using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarShareAd.Tablets;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.AdvertisementCounts
{
    [Authorize]
    [RemoteService(IsEnabled = false)]
    public class AdvertisementCountMobileAppService : CarShareAdAppService, IAdvertisementCountMobileAppService
    {
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IRepository<AdvertisementCount, Guid> _advertisementCountRepository;

        public AdvertisementCountMobileAppService(IRepository<Tablet, Guid> tabletRepository, IRepository<AdvertisementCount, Guid> advertisementCountRepository)
        {
            _tabletRepository = tabletRepository;
            _advertisementCountRepository = advertisementCountRepository;
        }

        public async Task UpdateAdvertisementCount(List<UpdateAdvertisementCountDto> input)
        {
            foreach (var item in input)
            {
                var tablet = await _tabletRepository.GetAsync(item.TabletId);
                await _advertisementCountRepository.InsertAsync(new AdvertisementCount(tablet.VehicleId,
                    item.AdvertisementId, DateTime.Now, item.Count, item.TabletId));
            }
        }
    }
}
