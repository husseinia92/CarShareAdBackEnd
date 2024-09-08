using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.Dashboard;
using System.Threading.Tasks;
using System;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.Users;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading;
using Microsoft.Extensions.Localization;
using System.Linq;
using Microsoft.Extensions.Configuration;

namespace CarShareAd.Web.Pages.Dashboard
{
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
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public string HiddenStartDate { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public string HubUpdatesIn { get; set; }
        [BindProperty(SupportsGet = true)]
        public bool DisableHubUpdate { get; set; }
        [BindProperty(SupportsGet = true)]
        public bool EnableHubUpdate { get; set; }

        public IndexModel(
          IAdvertisementAppService advertisementAppService,
          IAdvertiserAppService advertiserAppService,
          IdentityUserManager identityUserManager,
          IDashboardAppService dashboardAppService,
          ICurrentUser currentUser,
          IDataFilter dataFilter,
          IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
          IUtility utility, IConfiguration configuration)
        {
            _advertisementAppService = advertisementAppService;
            _advertiserAppService = advertiserAppService;
            _identityUserManager = identityUserManager;
            _dashboardAppService = dashboardAppService;
            _currentUser = currentUser;
            _dataFilter = dataFilter;
            _stringLocalizer = stringLocalizer;
            _utility = utility;
            _configuration = configuration;
        }

        public async Task OnGetAsync()
        {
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

                var recentAdvertisement = advertisements.MaxBy(e => e.CreationTime);
                var formattedStartDate = recentAdvertisement!.StartDate.Date.ToString("yyyy/MM/dd hh:mm"); 
                StartDate = formattedStartDate;
                EndDate = DateTime.Now.ToString("yyyy/MM/dd hh:mm");
                HiddenStartDate = formattedStartDate;
                if (!int.TryParse(_configuration["Dashboard:LocationHubSyncEveryInSeconds"],
                    out int hubUpdatesIn))
                {
                    hubUpdatesIn = 30;
                }
                HubUpdatesIn = Convert.ToString(hubUpdatesIn);

                await Parallel.ForEachAsync(advertisements, parallelOptions, async (advertisement, ct) =>
                {
                    var advertisementItem = new SelectListItem()
                    {
                        Value = Convert.ToString(advertisement.Id),
                        Text = advertisement.Name,
                        Selected = advertisement == recentAdvertisement
                    };
                    Advertisements.Add(advertisementItem);
                });
            }
        }

        public async Task<JsonResult> OnGetFilteredDataAsync(Guid? advertisementId, DateTime? fromDate, DateTime? toDate)
        {
            DashboardStatisticsDto? result = new();

            if (toDate.HasValue)
            {
                toDate = toDate.Value.AddDays(1).AddTicks(-1);
            }

            if (fromDate == null || toDate == null)
            {
                //var advertisement = await _dashboardAppService.GetAdvertisement(AdvertisementId);
                //fromDate ??= advertisement.StartDate;
                //toDate ??= DateTime.Now;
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
            if (endDate.HasValue)
            {
                endDate = endDate.Value.AddDays(1).AddTicks(-1);
            }

            if (startDate == null || endDate == null)
            {
                //var advertisement = await _dashboardAppService.GetAdvertisement(AdvertisementId);
                //startDate ??= advertisement.StartDate;
                //endDate ??= DateTime.Now;
                return new JsonResult(new List<DailyStatisticsDto>());
            }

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
            if (endDate.HasValue)
            {
                endDate = endDate.Value.AddDays(1).AddTicks(-1);
            }

            if (startDate == null || endDate == null)
            {
                //var advertisement = await _dashboardAppService.GetAdvertisement(AdvertisementId);
                //startDate ??= advertisement.StartDate;
                //endDate ??= DateTime.Now;
                return new JsonResult(new List<LocationDto>());
            }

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
}
