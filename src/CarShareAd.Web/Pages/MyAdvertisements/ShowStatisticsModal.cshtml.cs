using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;
using System.Threading.Tasks;
using System;
using CarShareAd.Enums;
using Microsoft.Extensions.Localization;
using CarShareAd.Dashboard;

namespace CarShareAd.Web.Pages.MyAdvertisements
{
    public class ShowStatisticsModalModel : PageModel
    {
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IDashboardAppService _dashboardAppService;
        public string NotStartedMessage { get; set; }
        public string DashboardUrl { get; set; }

        public ShowStatisticsModalModel(IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IDashboardAppService dashboardAppService)
        {
            _stringLocalizer = stringLocalizer;
            _dashboardAppService = dashboardAppService;
        }

        public async Task OnGetAsync(Guid id, string name, AdvertisementStatus status, DateTime startDate, DateTime endDate)
        {
            if (status == AdvertisementStatus.Active) 
            {
                DashboardUrl = $"/Index?id={id}";
            }
            if (status == AdvertisementStatus.NotStarted)
            {
                NotStartedMessage = _stringLocalizer.GetString("NotStartedMessage", name , startDate);
            }
        }
    }
}
