using CarShareAd.Advertisements;
using CarShareAd.ScanCounts;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class ExternalModel : CarShareAdPageModel
    {
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IRepository<Advertisement, Guid> _advertisementRepository;
        private readonly IRepository<ScanCount, Guid> _scanCountRepository;

        public ExternalModel(IAdvertisementAppService advertisementAppService, IRepository<Advertisement, Guid> advertisementRepository,
            IRepository<ScanCount, Guid> scanCountRepository)
        {
            _advertisementAppService = advertisementAppService;
            _advertisementRepository = advertisementRepository;
            _scanCountRepository = scanCountRepository;
        }

        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public string ExternalResourceURL { get; set; }

        public async Task OnGet(Guid Id)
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

                if (string.IsNullOrEmpty(isRefresh))
                {
                    Response.Cookies.Append("isRefresh", "true");
                    advertisement.ExternalResourceScanCount++;
                    await _scanCountRepository.InsertAsync(new ScanCount()
                    {
                        Date = DateTime.Now,
                        AdvertisementId = Id,
                        ScanType = Enums.ScanType.ExternalURL,
                    });
                }

                ExternalResourceURL = visibility.ExternalResourceURL;
            }
        }
    }
}
