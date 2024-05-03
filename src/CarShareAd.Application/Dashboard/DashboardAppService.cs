using CarShareAd.Repositories;
using System;
using System.Threading.Tasks;
using Volo.Abp;

namespace CarShareAd.Dashboard
{
	[RemoteService(IsEnabled = false)]
	public class DashboardAppService : CarShareAdAppService, IDashboardAppService
    {
        private readonly ICarShareAdDapperRepository _dapperRepository;
        public DashboardAppService(ICarShareAdDapperRepository dapperRepository)
        {
            _dapperRepository = dapperRepository; 
        }

        public async Task<DashboardStatisticsDto?> GetAdvertisementStatisticsAsync()
        {
            var parameters = new
            {
                AdvertisementId = new Guid("8A2648C0-C4BC-71C2-6CC9-3A1156851725"),
                StartDate = new DateTime(2024, 04, 01),
                EndDate = new DateTime(2024, 04, 30)
            };

            var result = await _dapperRepository.ExecuteStoredProcedureAsync<DashboardStatisticsDto>("GetAdvertisementStatistics", parameters);

            return result;
        }
    }
}
