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
using System.ComponentModel.DataAnnotations;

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

        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertisementId { get; set; }
        public List<SelectListItem> Advertisements { get; set; } = [];
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        public IndexModel(
          IAdvertisementAppService advertisementAppService,
          IAdvertiserAppService advertiserAppService,
          IdentityUserManager identityUserManager,
          IDashboardAppService dashboardAppService,
          ICurrentUser currentUser,
          IDataFilter dataFilter,
          IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _advertisementAppService = advertisementAppService;
            _advertiserAppService = advertiserAppService;
            _identityUserManager = identityUserManager;
            _dashboardAppService = dashboardAppService;
            _currentUser = currentUser;
            _dataFilter = dataFilter;
            _stringLocalizer = stringLocalizer;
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

                Advertisements.Add(new SelectListItem()
                {
                    Value = Guid.Empty.ToString(),
                    Selected = true,
                    Text = _stringLocalizer.GetString("SelectAdvertisement")
                });
                await Parallel.ForEachAsync(advertisements, parallelOptions, async (advertisement, ct) =>
                {
                    var advertisementItem = new SelectListItem()
                    {
                        Value = Convert.ToString(advertisement.Id),
                        Text = advertisement.Name
                    };
                    Advertisements.Add(advertisementItem);
                });
            }
        }

        public async Task<JsonResult> OnGetFilteredDataAsync(Guid? advertisementId, DateTime? fromDate, DateTime? toDate)
        {
            if (toDate.HasValue)
            {
                toDate = toDate.Value.AddDays(1).AddTicks(-1);
            }

            if (fromDate == null || toDate == null)
            {
                var advertisement = await _dashboardAppService.GetAdvertisement(AdvertisementId);
                fromDate ??= advertisement.StartDate;
                toDate ??= advertisement.EndDate;
            }

            var parameters = new
            {
                AdvertisementId = advertisementId,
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
                totalAdTime = FormatAdTime(result.TotalAdTimeInSeconds),
                totalVoucherScans = result.VoucherScanCountFiltered,
                totalVoucherDownloads = result.VoucherDownloadsCountFiltered
            });
        }

        public async Task<JsonResult> OnGetDailyStatisticsAsync(Guid? advertisementId, DateTime? startDate, DateTime? endDate)
        {
            if (endDate.HasValue)
            {
                endDate = endDate.Value.AddDays(1).AddTicks(-1);
            }

            if (startDate == null || endDate == null)
            {
                var advertisement = await _dashboardAppService.GetAdvertisement(AdvertisementId);
                startDate ??= advertisement.StartDate;
                endDate ??= advertisement.EndDate;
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
                var advertisement = await _dashboardAppService.GetAdvertisement(AdvertisementId);
                startDate ??= advertisement.StartDate;
                endDate ??= advertisement.EndDate;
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

        public string FormatAdTime(double totalAdTimeInSeconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(totalAdTimeInSeconds);

            if (time.TotalSeconds < 60)
            {
                return $"{time.Seconds} {_stringLocalizer.GetString("AdTimeInSeconds")}";
            }
            else if (time.TotalMinutes < 60)
            {
                return $"{time.Minutes} {_stringLocalizer.GetString("AdTimeInMinutes")} - {time.Seconds} {_stringLocalizer.GetString("AdTimeInSeconds")}";
            }
            else if (time.TotalHours < 24)
            {
                return $"{(int)time.TotalHours} {_stringLocalizer.GetString("AdTimeInHours")} - {time.Minutes} {_stringLocalizer.GetString("AdTimeInMinutes")}";
            }
            else
            {
                return $"{(int)time.TotalDays} {_stringLocalizer.GetString("AdTimeInDays")} - {(int)time.TotalHours % 24} {_stringLocalizer.GetString("AdTimeInHours")}";
            }
        }
    }
}
