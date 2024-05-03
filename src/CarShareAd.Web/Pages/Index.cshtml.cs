using CarShareAd.Dashboard;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages;

public class IndexModel : CarShareAdPageModel
{
    private readonly IDashboardAppService  _dashboardAppService;
    public IndexModel(IDashboardAppService dashboardAppService)
    {
        _dashboardAppService = dashboardAppService;
    }
    public async Task OnGetAsync()
    {
        await _dashboardAppService.GetAdvertisementStatisticsAsync();
    }
}
