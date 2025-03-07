using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.Dashboard;
using CarShareAd.Web.Dashboard;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace CarShareAd.Web.Pages;

public class IndexModel : CarShareAdPageModel
{
    private readonly IAdvertisementAppService _advertisementAppService;
    private readonly IAdvertiserAppService _advertiserAppService;
    private readonly IDashboardAppService _dashboardAppService;
    private readonly IdentityUserManager _identityUserManager;
    private readonly ICurrentUser _currentUser;
    private readonly IDataFilter _dataFilter;
    private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
    private readonly IUtility _utility;
    private readonly IConfiguration _configuration;

    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid AdvertisementId { get; set; }
    public List<SelectListItem> Advertisements { get; set; } = [];
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public DateTime HiddenStartDate { get; set; }
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public DateTime HiddenEndDate { get; set; }
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public string HubUpdatesIn { get; set; }
    [BindProperty(SupportsGet = true)]
    public bool DisableHubUpdate { get; set; }
    [BindProperty(SupportsGet = true)]
    public bool EnableHubUpdate { get; set; }
    [BindProperty(SupportsGet = true)]
    public bool IsSelectDisabled { get; set; }
    [BindProperty(SupportsGet = true)]
    public string Logo { get; set; }

    public IndexModel(
      IAdvertisementAppService advertisementAppService,
      IAdvertiserAppService advertiserAppService,
      IdentityUserManager identityUserManager,
      IDashboardAppService dashboardAppService,
      ICurrentUser currentUser,
      IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
      IUtility utility, IConfiguration configuration)
    {
        _advertisementAppService = advertisementAppService;
        _advertiserAppService = advertiserAppService;
        _identityUserManager = identityUserManager;
        _dashboardAppService = dashboardAppService;
        _currentUser = currentUser;
        _stringLocalizer = stringLocalizer;
        _utility = utility;
        _configuration = configuration;
    }

    public async Task OnGetAsync(Guid? id)
    {
        Logo = _configuration.GetSection("DefaultLogoPath").Value!;
        List<AdvertisementDto> advertisements = [];
        var user = await _identityUserManager.GetUserAsync(User);
        if (user != null)
        {
            if (_currentUser.IsInRole("admin"))
            {
                advertisements = await _dashboardAppService.GetAdvertisements(null);
            }
            else
            {
                if (user.ExtraProperties.TryGetValue("AdvertiserId", out var advertiserIdObj)
                              && advertiserIdObj is Guid advertiserId)
                {
                    advertisements = await _dashboardAppService.GetAdvertisements(advertiserId);
                }
            }

            var cts = new CancellationTokenSource();
            ParallelOptions parallelOptions = new()
            {
                MaxDegreeOfParallelism = 1,
                CancellationToken = cts.Token
            };

            if (advertisements.Count > 0) 
            {
                var selected = new AdvertisementDto();
                if (id.HasValue)
                {
                    selected = advertisements.Where(e => e.Id == id.Value).FirstOrDefault();
                    IsSelectDisabled = true;
                }
                else
                {
                    selected = advertisements.MaxBy(e => e.CreationTime);
                }
                StartDate = selected!.StartDate.Date;
                HiddenStartDate = StartDate.Date;
                EndDate = DateTime.Now.Date;
                HiddenEndDate = EndDate.Date;
                if (!int.TryParse(_configuration["Dashboard:HubSyncEveryInSeconds"],
                    out int hubUpdatesIn))
                {
                    hubUpdatesIn = 30;
                }
                HubUpdatesIn = Convert.ToString(hubUpdatesIn);

                if (id.HasValue)
                {
                    Advertisements.Add(new SelectListItem() { 
                        Selected = true,
                        Text = selected.Name,
                        Value = Convert.ToString(selected.Id)
                    });
                }
                else
                {
                    await Parallel.ForEachAsync(advertisements, parallelOptions, async (advertisement, ct) =>
                    {
                        var advertisementItem = new SelectListItem()
                        {
                            Value = Convert.ToString(advertisement.Id),
                            Text = advertisement.Name,
                            Selected = advertisement == selected
                        };
                        Advertisements.Add(advertisementItem);
                    });
                }    
            }
            else
            {
                Advertisements.Add(new SelectListItem()
                {
                    Value = "-1",
                    Selected = true,
                    Text =  _stringLocalizer.GetString("NoAdvertisementsSelectItem")
                });
            }
        }
    }

    public async Task<JsonResult> OnGetFilteredDataAsync(Guid? advertisementId, DateTime? fromDate, DateTime? toDate)
    {
        EndDate = DateTime.Now;
        HiddenEndDate = EndDate;
        DashboardStatisticsDto? result = new();

        if (fromDate == null || toDate == null)
        {
            result.FormattedTotalAdTime = _utility.FormatAdTime(result.TotalAdTimeInSeconds);
            return new JsonResult(result);
        }

        var parameters = new
        {
            AdvertisementId = advertisementId,
            StartDate = fromDate.Value,
            EndDate = toDate.Value
        };

        result = await _dashboardAppService.GetAdvertisementStatisticsAsync(parameters.AdvertisementId, parameters.StartDate, parameters.EndDate);

        if (result == null)
            return new JsonResult(new { error = "No data found" });
        else
        {
            result.FormattedTotalAdTime = _utility.FormatAdTime(result.TotalAdTimeInSeconds);
        }

        return new JsonResult(result);
    }

    public async Task<JsonResult> OnGetDailyStatisticsAsync(Guid? advertisementId, DateTime? startDate, DateTime? endDate)
    {
        EndDate = DateTime.Now;
        HiddenEndDate = EndDate;

        if (startDate == null || endDate == null)
        {
            return new JsonResult(new List<DailyStatisticsDto>());
        }

        var parameters = new
        {
            AdvertisementId = advertisementId,
            StartDate = startDate.Value,
            EndDate = endDate.Value
        };

        var result = await _dashboardAppService.GetDailyStatisticsAsync(parameters.AdvertisementId, parameters.StartDate, parameters.EndDate);
        return new JsonResult(result);
    }

    public async Task<JsonResult> OnGetVehiclesGeoLocationsAsync(Guid? advertisementId, DateTime? startDate, DateTime? endDate)
    {
        EndDate = DateTime.Now;
        HiddenEndDate = EndDate;

        if (startDate == null || endDate == null)
        {
            return new JsonResult(new List<LocationDto>());
        }

        var parameters = new
        {
            AdvertisementId = advertisementId,
            StartDate = startDate.Value,
            EndDate = endDate.Value
        };

        var result = await _dashboardAppService.GetVehiclesGeoLocationAsync(parameters.AdvertisementId, parameters.StartDate, parameters.EndDate);
        return new JsonResult(result);
    }

    public async Task<JsonResult> OnGetChangeAdvertisementAsync(Guid? advertisementId)
    {
        var advertisement = await _dashboardAppService.GetAdvertisement(advertisementId!.Value);

        if (advertisement != null)
        {
            StartDate = advertisement!.StartDate.Date;
            HiddenStartDate = StartDate.Date;
            EndDate = DateTime.Now.Date;
            HiddenEndDate = EndDate.Date;

            return new JsonResult(new { HiddenStartDate, HiddenEndDate });
        }

        return new JsonResult(null); ;
    }
}
