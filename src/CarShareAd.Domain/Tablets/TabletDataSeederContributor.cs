using CarShareAd.Vehicles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Tablets
{
    public class TabletDataSeederContributor : IDataSeedContributor, ITransientDependency
    {
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        public TabletDataSeederContributor(IRepository<Tablet, Guid> tabletRepository)
        {
            _tabletRepository = tabletRepository;
        }
        public async Task SeedAsync(DataSeedContext context)
        {
            if (await _tabletRepository.GetCountAsync() > 0)
                return;

            //await _tabletRepository.InsertAsync(
            //    new Tablet
            //    {
            //        AdvertisementsLastSyncDate = DateTime.Now,
            //        BrandName = "samsung",
            //        CreationTime = DateTime.Now,
            //        CreatorId = Guid.Parse("3B31CEFE-0404-5C29-96E4-3A109F118989"),
            //        InstallationPlacement = Enums.InstallationPlacement.FrontSeat,
            //        Status = Enums.TabletStatus.Active,
            //        UniqueNumber = 1,
            //        VehicleId = Guid.Parse("340D8E1A-9411-0FD4-290E-3A10B089F39A")
            //    },
            //    autoSave: true
            //);

            //await _tabletRepository.InsertAsync(
            //    new Tablet
            //    {
            //        AdvertisementsLastSyncDate = DateTime.Now,
            //        BrandName = "huawei",
            //        CreationTime = DateTime.Now,
            //        CreatorId = Guid.Parse("3B31CEFE-0404-5C29-96E4-3A109F118989"),
            //        InstallationPlacement = Enums.InstallationPlacement.BackRightSeat,
            //        Status = Enums.TabletStatus.Active,
            //        UniqueNumber = 1,
            //        VehicleId = Guid.Parse("9D0B9840-652C-E974-FA36-3A10B087DC88")
            //    },
            //    autoSave: true
            //);

            //await _tabletRepository.InsertAsync(
            //    new Tablet
            //    {
            //        AdvertisementsLastSyncDate = DateTime.Now,
            //        BrandName = "apple",
            //        CreationTime = DateTime.Now,
            //        CreatorId = Guid.Parse("3B31CEFE-0404-5C29-96E4-3A109F118989"),
            //        InstallationPlacement = Enums.InstallationPlacement.BackLeftSeat,
            //        Status = Enums.TabletStatus.Damaged,
            //        UniqueNumber = 1,
            //        VehicleId = Guid.Parse("9B8578E6-938E-C53C-97F3-3A10B080E3E0")
            //    },
            //    autoSave: true
            //);
        }
    }
}
