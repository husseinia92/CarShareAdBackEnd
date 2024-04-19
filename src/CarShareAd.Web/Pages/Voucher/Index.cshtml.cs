using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.IO.Pipelines;
using System.Threading.Tasks;
using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.ScanCounts;
using CarShareAd.Voucher;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.StaticFiles;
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
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IRepository<Advertisement, Guid> _repository;
        private readonly IRepository<ScanCount, Guid> _scanCountRepository;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IAdvertiserAppService _advertiserAppService;
        private readonly IRepository<VoucherDownload, Guid> _voucherRepository;

        public IndexModel(IAdvertisementAppService advertisementAppService,
            IRepository<Advertisement, Guid> repository,
            IRepository<ScanCount, Guid> scanCountRepository,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IAdvertiserAppService advertiserAppService,
            IRepository<VoucherDownload, Guid> voucherRepository)
        {
            _advertisementAppService = advertisementAppService;
            _repository = repository;
            _scanCountRepository = scanCountRepository;
            _stringLocalizer = stringLocalizer;
            _advertiserAppService = advertiserAppService;
            _voucherRepository = voucherRepository;
        }

        public async Task OnGet([FromQuery] Guid Id)
        {
            AdvertisementId = Id;
            AdvertiserName = await _advertiserAppService
               .GetAdvertiserNameByIdByAdvertisementId(AdvertisementId);
            var isRefresh = Request.Cookies["isRefresh"];
            DownloadResource = await _advertisementAppService.DownloadResource(Id, "_voucher");
            using (var memoryStream = new MemoryStream())
            {
                DownloadResource.File.CopyTo(memoryStream);
                Image = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
            }
            var downloadLogo = await _advertisementAppService.DownloadResource(Id, "_logo");
            using (var memoryStream = new MemoryStream())
            {
                downloadLogo.File.CopyTo(memoryStream);
                LogoUrl = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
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
                Response.Cookies.Append("isRefresh", "true");
                var advertisement = await _repository.GetAsync(Id);
                advertisement.VoucherScanCount++;
                await _scanCountRepository.InsertAsync(new ScanCount() { 
                Date = DateTime.Now,
                AdvertisementId = Id,
                ScanType = Enums.ScanType.Voucher
                });      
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
                    AdvertisementId = AdvertisementId
                });
            }
        }
    }
}
