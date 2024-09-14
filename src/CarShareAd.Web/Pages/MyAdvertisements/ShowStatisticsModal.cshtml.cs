using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using System;
using CarShareAd.Enums;
using Microsoft.Extensions.Localization;
using CarShareAd.Dashboard;
using CarShareAd.Web.Dashboard;
using CarShareAd.Advertisements;

namespace CarShareAd.Web.Pages.MyAdvertisements
{
    public class ShowStatisticsModalModel : PageModel
    {
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IDashboardAppService _dashboardAppService;
        private readonly IUtility _utility;
        public string NotStartedMessage { get; set; }
        public string DashboardUrl { get; set; }
        public DashboardStatisticsDto? DashboardStatistics { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Name { get; set; }

        public ShowStatisticsModalModel(IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IDashboardAppService dashboardAppService, IUtility utility)
        {
            _stringLocalizer = stringLocalizer;
            _dashboardAppService = dashboardAppService;
            _utility = utility;
        }

        public async Task OnGetAsync(Guid id, string name, AdvertisementStatus status, DateTime startDate, DateTime endDate)
        {
            if (status == AdvertisementStatus.Active) 
            {
                DashboardUrl = $"/Index?id={id}";
            }
            else if (status == AdvertisementStatus.NotStarted)
            {
                NotStartedMessage = _stringLocalizer.GetString("NotStartedMessage", name , startDate.ToString("dddd dd/MM/yyyy hh:mm"));
            }
            else if (status == AdvertisementStatus.Expired)
            {
                DashboardStatistics = await _dashboardAppService.GetAdvertisementStatisticsAsync(id, startDate, endDate);
                if (DashboardStatistics != null)
                {
                    StartDate = startDate;
                    EndDate = endDate;
                    Name = name;
                    string formattedAdTime = _utility.FormatAdTime(DashboardStatistics!.TotalAdTimeInSeconds);
                    DashboardStatistics.FormattedTotalAdTime = formattedAdTime;
                }
            } 
        }
    }
}
