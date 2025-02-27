using CarShareAd.Advertisements;
using CarShareAd.AdvertisementsLeads;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Advertisers;
using CarShareAd.ScanCounts;
using CarShareAd.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Web.Pages.AdvertisementsLeads
{
    public class InfoModel : CarShareAdPageModel
    {
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IAdvertisementLeadAppService _advertisementLeadAppService;
        private readonly IAdvertiserAppService _advertiseiserAppService;
        private readonly IRepository<Advertisement, Guid> _repository;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IRepository<ScanCount, Guid> _scanCountRepository;
        private readonly IGoogleCaptchaService _googleCaptchaService;
        public InfoModel(IAdvertisementAppService advertisementAppService,
            IRepository<Advertisement, Guid> repository,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
            IAdvertisementLeadAppService advertisementLeadAppService,
            IRepository<ScanCount, Guid> scanCountRepository,
            IAdvertiserAppService advertiserAppService,
            IGoogleCaptchaService googleCaptchaService)
        {
            _advertisementAppService = advertisementAppService;
            _repository = repository;
            _stringLocalizer = stringLocalizer;
            _advertisementLeadAppService = advertisementLeadAppService;
            _scanCountRepository = scanCountRepository;
            _advertiseiserAppService = advertiserAppService;
            _googleCaptchaService = googleCaptchaService;
        }

        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertisementId { get; set; }
        public string LogoUrl { get; set; }
        public string Description { get; set; }
        public string DescriptionHighlighted { get; set; }
        public string AdvertiserName { get; set; }
        [BindProperty(SupportsGet = true)]
        [StringLength(1000)]
        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }
        [BindProperty(SupportsGet = true)]
        public AddLeadDto AddLeadDto { get; set; }

        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public string CaptchaInput { get; set; }

        public async Task OnGet(Guid Id, string notes)
        {
            var isRefresh = Request.Cookies["isRefresh"];
            var showSuccessMsg = Request.Cookies["showSuccessMsg"];
            var showErrorMsg = Request.Cookies["showErrorMsg"];
            var showInvalidCaptchaMsg = Request.Cookies["showInvalidCaptchaMsg"];

            AdvertisementId = Id;
            LogoUrl = "/images/logo/leptonx/logo-dark.png";
            Description = _stringLocalizer.GetString("LeadPageDescription");
            DescriptionHighlighted = _stringLocalizer.GetString("LeadPageDescriptionHighlighted");
            AdvertiserName = await _advertiseiserAppService
                .GetAdvertiserNameByIdByAdvertisementId(AdvertisementId);
            var downloadLogo = await _advertisementAppService.DownloadResource(Id, "_logo");
            using (var memoryStream = new MemoryStream())
            {
                downloadLogo.File.CopyTo(memoryStream);
                LogoUrl = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
            }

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
                advertisement.LeadScanCount++;
                await _scanCountRepository.InsertAsync(new ScanCount()
                {
                    Date = DateTime.Now,
                    AdvertisementId = Id,
                    ScanType = Enums.ScanType.Lead
                });
            }

            if (!string.IsNullOrEmpty(showSuccessMsg))
            {
                TempData["SuccessMessage"] = "SuccessAdvertisementLeadAdditionMessage";
                Response.Cookies.Delete("showSuccessMsg");
            }

            if (!string.IsNullOrEmpty(showErrorMsg))
            {
                TempData["ErrorMessage"] = "ErrorAdvertisementLeadAdditionMessage";
                Response.Cookies.Delete("showErrorMsg");
            }
            
            if (!string.IsNullOrEmpty(showInvalidCaptchaMsg))
            {
                TempData["InvalidCaptchaMessage"] = "ErrorInvalidCaptchaMessage";
                Response.Cookies.Delete("showInvalidCaptchaMsg");
            }

            if (!string.IsNullOrWhiteSpace(notes))
            {
                Notes = notes;
            }
        }

        public async Task<IActionResult> OnPost()
        {

            var isCaptchaValid = await _googleCaptchaService.VerifyToken(CaptchaInput);
            if (isCaptchaValid)
            {

                // Check if AddLeadDto is null
                if (AddLeadDto == null)
                {
                    Response.Cookies.Append("showErrorMsg", "true");
                    return Redirect(HttpContext.Request.Path + $"?id={AdvertisementId}&notes={Notes}");
                }

                // Check if LeadEmailAddress and LeadPhoneNumber are both empty
                if (string.IsNullOrEmpty(AddLeadDto.LeadEmailAddress) && string.IsNullOrEmpty(AddLeadDto.LeadPhoneNumber))
                {
                    Response.Cookies.Append("showErrorMsg", "true");
                    return Redirect(HttpContext.Request.Path + $"?id={AdvertisementId}&notes={Notes}");
                }

                // Check if AdvertisementId is empty
                if (AdvertisementId == Guid.Empty)
                {
                    return BadRequest();
                }

                // Check if LeadPhoneNumber is not valid and LeadEmailAddress is empty or not valid
                if (!IsValidPhoneNumber(AddLeadDto.LeadPhoneNumber) && (string.IsNullOrWhiteSpace(AddLeadDto.LeadEmailAddress) || !IsValidEmail(AddLeadDto.LeadEmailAddress)))
                {
                    Response.Cookies.Append("showErrorMsg", "true");
                    return Redirect(HttpContext.Request.Path + $"?id={AdvertisementId}&notes={Notes}");
                }

                // Check if LeadEmailAddress is not valid and LeadPhoneNumber is empty or not valid
                if (!IsValidEmail(AddLeadDto.LeadEmailAddress) && (string.IsNullOrWhiteSpace(AddLeadDto.LeadPhoneNumber) || !IsValidPhoneNumber(AddLeadDto.LeadPhoneNumber)))
                {
                    Response.Cookies.Append("showErrorMsg", "true");
                    return Redirect(HttpContext.Request.Path + $"?id={AdvertisementId}&notes={Notes}");
                }

                await _advertisementLeadAppService.AddLead(AddLeadDto, AdvertisementId, Notes);
                Response.Cookies.Append("showSuccessMsg", "true");
                return Redirect(HttpContext.Request.Path + $"?id={AdvertisementId}");
            }
            else
            {
                Response.Cookies.Append("showInvalidCaptchaMsg", "true");
                return Redirect(HttpContext.Request.Path + $"?id={AdvertisementId}&notes={Notes}");
            }
        }

        private bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber)) return false;
            string pattern = @"^\d{10}$";
            return Regex.IsMatch(phoneNumber, pattern);
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }
    }
}
