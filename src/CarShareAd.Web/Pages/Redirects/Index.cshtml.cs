using CarShareAd.Advertisements;
using CarShareAd.ScanCounts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Web.Pages.Redirects
{
    public class IndexModel : CarShareAdPageModel
    {
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IRepository<Advertisement, Guid> _advertisementRepository;
        private readonly IRepository<ScanCount, Guid> _scanCountRepository;

        public IndexModel(IAdvertisementAppService advertisementAppService, IRepository<Advertisement, Guid> advertisementRepository,
            IRepository<ScanCount, Guid> scanCountRepository)
        {
            _advertisementAppService = advertisementAppService;
            _advertisementRepository = advertisementRepository;
            _scanCountRepository = scanCountRepository;
        }

        [BindProperty(SupportsGet = true)]
        public string ExternalResourceURL { get; set; }
        [BindProperty(SupportsGet = true)]
        public string Longitude { get; set; }
        [BindProperty(SupportsGet = true)]
        public string Latitude { get; set; }

        public async Task OnGet(Guid Id, string location)
        {
            var visibility = await _advertisementAppService.CheckAdvertisementVisibilityFeatures(Id);
            if (!visibility.IsExternalResourceEnabled || string.IsNullOrWhiteSpace(visibility.ExternalResourceURL))
            {
                TempData["ExternalResourceDisabled"] = "ExternalResourceDisabled";
            }
            else
            {
                var advertisement = await _advertisementRepository.GetAsync(Id);
                var isRefresh = Request.Cookies["isRefresh"];
                try
                {
                    if (!string.IsNullOrWhiteSpace(location))
                    {
                        Longitude = location.Split(',')[0];
                        Latitude = location.Split(',')[1];
                    }
                }
                catch (Exception)
                { }

                if (string.IsNullOrEmpty(isRefresh))
                {
                    Response.Cookies.Append("isRefresh", "true", new CookieOptions
                    {
                        Expires = DateTime.UtcNow.AddMinutes(10),
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict
                    });
                    advertisement.ExternalResourceScanCount++;
                    await _scanCountRepository.InsertAsync(new ScanCount()
                    {
                        Date = DateTime.Now,
                        AdvertisementId = Id,
                        ScanType = Enums.ScanType.ExternalURL,
                        Longitude = !string.IsNullOrWhiteSpace(Longitude) ? Longitude : "",
                        Latitude = !string.IsNullOrWhiteSpace(Latitude) ? Latitude : ""
                    });
                }

                ExternalResourceURL = visibility.ExternalResourceURL;
            }
        }
    }
}
