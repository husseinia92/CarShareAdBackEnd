using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.ScanCounts;
using CarShareAd.Voucher;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Web.Pages.Voucher
{
    public class IndexModel : CarShareAdPageModel
    {
        [BindProperty]
        public string Image { get; set; }
        public string DescriptionAR { get; set; }
        public string DescriptionEN { get; set; }
        public string TitleAR { get; set; }
        public string TitleEN { get; set; }
        public string DownloadBtnAR { get; set; }
        public string DownloadBtnEN { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertisementId { get; set; }
        [BindProperty(SupportsGet = true)]
        public DownloadResourceDto DownloadResource { get; set; }
        public string LogoUrl { get; set; }
        public string AdvertiserName { get; set; }
        public string ErrorMsgAR { get; set; }
        public string ErrorMsgEN { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public string Longitude { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public string Latitude { get; set; }

        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IRepository<Advertisement, Guid> _repository;
        private readonly IRepository<ScanCount, Guid> _scanCountRepository;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IAdvertiserAppService _advertiserAppService;
        private readonly IRepository<VoucherDownload, Guid> _voucherRepository;
        private readonly IConfiguration _configuration;

        public IndexModel(IAdvertisementAppService advertisementAppService,
            IRepository<Advertisement, Guid> repository,
            IRepository<ScanCount, Guid> scanCountRepository,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IAdvertiserAppService advertiserAppService,
            IRepository<VoucherDownload, Guid> voucherRepository,
            IConfiguration configuration)
        {
            _advertisementAppService = advertisementAppService;
            _repository = repository;
            _scanCountRepository = scanCountRepository;
            _stringLocalizer = stringLocalizer;
            _advertiserAppService = advertiserAppService;
            _voucherRepository = voucherRepository;
            _configuration = configuration;
        }

        public async Task OnGet([FromQuery] Guid Id, [FromQuery] string location)
        {
            var visibility = await _advertisementAppService.CheckAdvertisementVisibilityFeatures(Id);
            if (!visibility.IsVoucherEnabled)
            {
                TempData["VoucherDisabled"] = "VoucherDisabled";
            }
            else
            {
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
                AdvertisementId = Id;
                AdvertiserName = await _advertiserAppService
                   .GetAdvertiserNameByIdByAdvertisementId(AdvertisementId);
                var isRefresh = Request.Cookies["isRefresh"];
                DownloadResource = await _advertisementAppService.DownloadResource(Id, "_voucher");
                if (DownloadResource != null && DownloadResource.Success)
                {
                    using var memoryStream = new MemoryStream();
                    DownloadResource.File.CopyTo(memoryStream);
                    Image = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
                }
                else
                {
                    CultureInfo.CurrentCulture = new CultureInfo("ar");
                    CultureInfo.CurrentUICulture = new CultureInfo("ar");
                    ErrorMsgAR = _stringLocalizer.GetString("ErrorVoucherNotFound");
                    CultureInfo.CurrentCulture = new CultureInfo("en");
                    CultureInfo.CurrentUICulture = new CultureInfo("en");
                    ErrorMsgEN = _stringLocalizer.GetString("ErrorVoucherNotFound");
                    TempData["ErrorMessage"] = "ErrorVoucherNotFoundMessage";
                }

                var downloadLogo = await _advertisementAppService.DownloadResource(Id, "_logo");
                if (downloadLogo != null && downloadLogo.Success)
                {
                    using var memoryStream = new MemoryStream();
                    downloadLogo.File.CopyTo(memoryStream);
                    LogoUrl = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
                }
                else
                {
                    LogoUrl = _configuration.GetSection("DefaultLogoPath").Value!;
                }

                CultureInfo.CurrentCulture = new CultureInfo("ar");
                CultureInfo.CurrentUICulture = new CultureInfo("ar");
                DescriptionAR = _stringLocalizer.GetString("VoucherDescription");
                TitleAR = _stringLocalizer.GetString("Voucher");
                DownloadBtnAR = _stringLocalizer.GetString("DownloadVoucher");
                CultureInfo.CurrentCulture = new CultureInfo("en");
                CultureInfo.CurrentUICulture = new CultureInfo("en");
                DescriptionEN = _stringLocalizer.GetString("VoucherDescription");
                TitleEN = _stringLocalizer.GetString("Voucher");
                DownloadBtnEN = _stringLocalizer.GetString("DownloadVoucher");

                if (string.IsNullOrEmpty(isRefresh))
                {
                    Response.Cookies.Append("isRefresh", "true", new CookieOptions
                    {
                        Expires = DateTime.UtcNow.AddMinutes(10),
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict
                    });
                    var advertisement = await _repository.GetAsync(Id);
                    advertisement.VoucherScanCount++;
                    await _scanCountRepository.InsertAsync(new ScanCount()
                    {
                        Date = DateTime.Now,
                        AdvertisementId = Id,
                        ScanType = Enums.ScanType.Voucher,
                        Longitude = !string.IsNullOrWhiteSpace(Longitude) ? Longitude : "",
                        Latitude = !string.IsNullOrWhiteSpace(Latitude) ? Latitude : ""
                    });
                }
            } 
        }

        public async Task<IActionResult> OnPost()
        {
            bool success = true;

            try
            {
                using var memoryStream = new MemoryStream();
                DownloadResource = await _advertisementAppService.DownloadResource(AdvertisementId, "_voucher");
                DownloadResource.File.CopyTo(memoryStream);
                byte[] imageData = memoryStream.ToArray();
                string contentType = Path.GetExtension(DownloadResource.FileName).Substring(1);
                Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{DownloadResource.FileName}\"");
                return File(imageData, $"image/{contentType}", DownloadResource.FileName);
            }
            catch (Exception)
            {
                success = false;
                throw;
            }
            finally
            {
                if (success)
                    await _voucherRepository.InsertAsync(new VoucherDownload()
                    {
                        Date = DateTime.Now,
                        AdvertisementId = AdvertisementId,
                        Longitude = !string.IsNullOrWhiteSpace(Longitude) ? Longitude : "",
                        Latitude = !string.IsNullOrWhiteSpace(Latitude) ? Latitude : ""
                    });
            }
        }
    }
}
