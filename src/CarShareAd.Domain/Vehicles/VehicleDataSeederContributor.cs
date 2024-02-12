using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Vehicles
{
    public class VehicleDataSeederContributor : IDataSeedContributor, ITransientDependency
    {
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;
        public VehicleDataSeederContributor(IRepository<Vehicle, Guid> vehicleRepository)
        {
            _vehicleRepository = vehicleRepository;
        }
        public async Task SeedAsync(DataSeedContext context)
        {
            if (await _vehicleRepository.GetCountAsync() > 0)
                return;

            await _vehicleRepository.InsertAsync(
                new Vehicle
                {
                    AvgDailyWorkingHours = 8,
                    ConcurrencyStamp = "",
                    CreationTime = DateTime.Now,
                    CreatorId = Guid.Parse("916321FA-F75D-1A8E-08D2-3A109EB1162D"),
                    DriverAddress = "ضاحية الاستقلال - عمان",
                    DriverAppName = "تكسي اف - جيني",
                    DriverAppRating = 4.78,
                    DriverName = "انس شطناوي",
                    DriverPhoneNumber = "0795020121",
                    LastModificationTime = DateTime.Now,
                    LastModifierId = Guid.Parse("916321FA-F75D-1A8E-08D2-3A109EB1162D"),
                    PlateNumber = "36-63952",
                    Status = Enums.DriverStatus.Active,
                    UniqueNumber = 10000,
                    WorkingStartDate = DateTime.Now,
                    DriverAppUserName = "daun",
                    TabletsCount = 0
                },
                autoSave: true
            );
        }
    }
}
