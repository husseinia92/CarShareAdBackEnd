using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Dashboard
{
    public interface IDashboardAppService
    {
        Task<DashboardStatisticsDto?> GetAdvertisementStatisticsAsync();
    }
}
