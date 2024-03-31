using CarShareAd.Advertisements;
using CarShareAd.AdvertisementsLeads;
using CarShareAd.AdvertisementsSettings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System;
using System.IO;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Web.Pages.AdvertisementsLeads
{
    public class InfoModel : CarShareAdPageModel
    {
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IRepository<Advertisement, Guid> _repository;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;

        public InfoModel(IAdvertisementAppService advertisementAppService,
            IRepository<Advertisement, Guid> repository,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _advertisementAppService = advertisementAppService;
            _repository = repository;
            _stringLocalizer = stringLocalizer;
        }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertisementId { get; set; }
        public string LogoUrl { get; set; }
        public string Description { get; set; }
        [BindProperty]
        public AddLeadDto AddLeadDto { get; set; }

        public async Task OnGet([FromRoute] Guid Id)
        {
            var isRefresh = Request.Cookies["isRefresh"];
            AdvertisementId = Id;
            LogoUrl = "/images/logo/leptonx/logo-dark.png";
            Description = _stringLocalizer.GetString("LeadPageDescription");
            var downloadLogo = await _advertisementAppService.DownloadVoucher(Id);
            using (var memoryStream = new MemoryStream())
            {
                downloadVoucherDto.File.CopyTo(memoryStream);
                Image = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
            }

            if (string.IsNullOrEmpty(isRefresh))
            {
                Response.Cookies.Append("isRefresh", "true");
                var advertisement = await _repository.GetAsync(Id);
                advertisement.LeadScanCount++;
            }
        }

        public IActionResult OnPost()
        {
            return null;
        }
    }
}
