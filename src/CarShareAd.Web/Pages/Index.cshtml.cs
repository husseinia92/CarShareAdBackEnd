using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.Dashboard;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace CarShareAd.Web.Pages;

public class IndexModel : CarShareAdPageModel
{
    private readonly IAdvertisementAppService _advertisementAppService;
    private readonly IAdvertiserAppService _advertiserAppService;
    private readonly IDashboardAppService  _dashboardAppService;
    private readonly IdentityUserManager _identityUserManager;
    private readonly ICurrentUser _currentUser;
    private readonly IDataFilter _dataFilter;

    public List<AdvertisementDto> Advertisements { get; private set; }

    public IndexModel(
          IAdvertisementAppService advertisementAppService,
          IAdvertiserAppService advertiserAppService,
          IdentityUserManager identityUserManager,
          IDashboardAppService dashboardAppService,
          ICurrentUser currentUser,
          IDataFilter dataFilter)
    {
        _advertisementAppService = advertisementAppService;
        _advertiserAppService = advertiserAppService;
        _identityUserManager = identityUserManager;
        _dashboardAppService = dashboardAppService;
        _currentUser = currentUser;
        _dataFilter = dataFilter;
    }

    public async Task OnGetAsync()
    {
        var user = await _identityUserManager.GetUserAsync(User);
        if (user != null)
        {
            if (_currentUser.IsInRole("admin"))
            {
                Advertisements = await _advertisementAppService.GetDashboardAdvertisements(null);
            }
            else
            {
                if (user.ExtraProperties.TryGetValue("AdvertiserId", out var advertiserIdObj)
                              && advertiserIdObj is Guid advertiserId)
                {
                    Advertisements = await _advertisementAppService.GetDashboardAdvertisements(advertiserId);
                }
            }     
        }
    }

    public async Task<JsonResult> OnGetFilteredDataAsync(Guid? advertisementId, DateTime? fromDate, DateTime? toDate)
    {
        var user = await _identityUserManager.GetUserAsync(User);
        if (user == null || !user.ExtraProperties.TryGetValue("AdvertiserId", out var advertiserIdObj) || !(advertiserIdObj is Guid advertiserId))
        {
            return new JsonResult(Unauthorized());
        }

        fromDate ??= new DateTime(1753, 1, 1);
        toDate ??= DateTime.MaxValue;
        
        var parameters = new
        {
            AdvertisementId = advertisementId ?? Guid.Empty,
            StartDate = fromDate.Value,
            EndDate = toDate.Value
        };

        var result = await _dashboardAppService.GetAdvertisementStatisticsAsync(parameters.AdvertisementId, parameters.StartDate, parameters.EndDate);

        if (result == null)
            return new JsonResult(new { error = "No data found" });

        return new JsonResult(new
        {
            totalVehiclesShowingAd = result.TotalNumberOfVehicles,
            totalFacesDisplayed = result.TotalAdDisplay,
            leadsCount = result.LeadScanCountFiltered,
            totalAdTime = result.TotalAdTimeInSeconds,
            totalVoucherScans = result.VoucherScanCountFiltered,
            totalVoucherDownloads = result.TotalVoucherDownloads
        });
    }

    public async Task<JsonResult> OnGetDailyStatisticsAsync(Guid? advertisementId, DateTime? startDate, DateTime? endDate)
    {
        startDate ??= new DateTime(1753, 1, 1);
        endDate ??= DateTime.MaxValue;

        var parameters = new
        {
            AdvertisementId = advertisementId ?? Guid.Empty,
            StartDate = startDate.Value,
            EndDate = endDate.Value
        };

        var result = await _dashboardAppService.GetDailyStatisticsAsync(parameters.AdvertisementId, parameters.StartDate, parameters.EndDate);
        return new JsonResult(result);
    }
    public async Task<JsonResult> OnGetVehiclesGeoLocationsAsync(Guid? advertisementId, DateTime? startDate, DateTime? endDate)
    {
        startDate ??= new DateTime(1753, 1, 1);
        endDate ??= DateTime.MaxValue;

        var parameters = new
        {
            AdvertisementId = advertisementId ?? Guid.Empty,
            StartDate = startDate.Value,
            EndDate = endDate.Value
        };

        var result = await _dashboardAppService.GetVehiclesGeoLocationAsync(parameters.AdvertisementId, parameters.StartDate, parameters.EndDate);
        return new JsonResult(result);
    }
}
