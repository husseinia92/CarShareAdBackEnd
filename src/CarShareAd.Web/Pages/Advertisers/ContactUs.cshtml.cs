using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.ScanCounts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using CarShareAd.AdvertisementsLeads;
using CarShareAd.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;

namespace CarShareAd.Web.Pages.Advertisers
{
    public class ContactUsModel : CarShareAdPageModel
    {
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IAdvertisementLeadAppService _advertisementLeadAppService;
        private readonly IAdvertiserAppService _advertiseiserAppService;
        private readonly IRepository<Advertisement, Guid> _repository;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        private readonly IRepository<ScanCount, Guid> _scanCountRepository;
        private readonly IGoogleCaptchaService _googleCaptchaService;
        private readonly IConfiguration _configuration;

        public ContactUsModel(IAdvertisementAppService advertisementAppService,
           IRepository<Advertisement, Guid> repository,
           IStringLocalizer<Localization.CarShareAdResource> stringLocalizer,
           IAdvertisementLeadAppService advertisementLeadAppService,
           IRepository<ScanCount, Guid> scanCountRepository,
           IAdvertiserAppService advertiserAppService,
           IGoogleCaptchaService googleCaptchaService,
           IConfiguration configuration)
        {
            _advertisementAppService = advertisementAppService;
            _repository = repository;
            _stringLocalizer = stringLocalizer;
            _advertisementLeadAppService = advertisementLeadAppService;
            _scanCountRepository = scanCountRepository;
            _advertiseiserAppService = advertiserAppService;
            _googleCaptchaService = googleCaptchaService;
            _configuration = configuration;
        }

        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid AdvertisementId { get; set; }
        public string LogoUrl { get; set; }
        public string DescriptionAR { get; set; }
        public string DescriptionEN { get; set; }
        public string DescriptionHighlighted { get; set; }
        public string AdvertiserName { get; set; }
        [BindProperty(SupportsGet = true)]
        public LeadContactUsDto? LeadContactUsDto { get; set; }
        public string SuccessMsgAR { get; set; }
        public string SuccessMsgEN { get; set; }
        public string FailureMsgAR { get; set; }
        public string FailureMsgEN { get; set; }
        public string TitleAR { get; set; }
        public string TitleEN { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public string CaptchaInput { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public string Longitude { get; set; }
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public string Latitude { get; set; }

        public async Task OnGet(Guid Id, string location, string notes)
        {
            var visibility = await _advertisementAppService.CheckAdvertisementVisibilityFeatures(Id);
            if (!visibility.IsLeadFormEnabled) 
            {
                TempData["LeadFormDisabled"] = "LeadFormDisabled";
            }
            else
            {
                var isRefresh = Request.Cookies["isRefresh"];
                var showSuccessMsg = Request.Cookies["showSuccessMsg"];
                var showErrorMsg = Request.Cookies["showErrorMsg"];
                var showInvalidCaptchaMsg = Request.Cookies["showInvalidCaptchaMsg"];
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
                AdvertiserName = await _advertiseiserAppService
                    .GetAdvertiserNameByAdvertisementId(AdvertisementId);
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
                DescriptionAR = _stringLocalizer.GetString("ContactUsDescription");
                SuccessMsgAR = _stringLocalizer.GetString("SuccessAdvertisementLeadAdditionMessage");
                FailureMsgAR = _stringLocalizer.GetString("ErrorAdvertisementLeadAdditionMessage");
                TitleAR = _stringLocalizer.GetString("LeadContactUs");
                CultureInfo.CurrentCulture = new CultureInfo("en");
                CultureInfo.CurrentUICulture = new CultureInfo("en");
                DescriptionEN = _stringLocalizer.GetString("ContactUsDescription");
                SuccessMsgEN = _stringLocalizer.GetString("SuccessAdvertisementLeadAdditionMessage");
                FailureMsgEN = _stringLocalizer.GetString("ErrorAdvertisementLeadAdditionMessage");
                TitleEN = _stringLocalizer.GetString("LeadContactUs");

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
                        ScanType = Enums.ScanType.Lead,
                        Longitude = !string.IsNullOrWhiteSpace(Longitude) ? Longitude : "",
                        Latitude = !string.IsNullOrWhiteSpace(Latitude) ? Latitude : ""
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
                    LeadContactUsDto.Notes = notes;
                }
            }
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string queryParam = $"?id={AdvertisementId}&location={Longitude},{Latitude}&notes={LeadContactUsDto.Notes}";

            var isCaptchaValid = await _googleCaptchaService.VerifyToken(CaptchaInput);
            if (isCaptchaValid)
            {
                // Check if AddLeadDto is null
                if (LeadContactUsDto == null)
                {
                    Response.Cookies.Append("showErrorMsg", "true");
                    return Redirect(HttpContext.Request.Path + queryParam);
                }

                // Check if LeadEmailAddress and LeadPhoneNumber are both empty
                if (string.IsNullOrEmpty(LeadContactUsDto.Email) && string.IsNullOrEmpty(LeadContactUsDto.Phone))
                {
                    Response.Cookies.Append("showErrorMsg", "true");
                    return Redirect(HttpContext.Request.Path + queryParam);
                }

                // Check if AdvertisementId is empty
                if (AdvertisementId == Guid.Empty)
                {
                    return BadRequest();
                }

                // Check if LeadPhoneNumber is not valid and LeadEmailAddress is empty or not valid
                if (!IsValidPhoneNumber(LeadContactUsDto.Phone)
                    && (string.IsNullOrWhiteSpace(LeadContactUsDto.Email)
                    || !IsValidEmail(LeadContactUsDto.Email)))
                {
                    Response.Cookies.Append("showErrorMsg", "true");
                    return Redirect(HttpContext.Request.Path + queryParam);
                }

                // Check if LeadEmailAddress is not valid and LeadPhoneNumber is empty or not valid
                if (!IsValidEmail(LeadContactUsDto.Email)
                    && (string.IsNullOrWhiteSpace(LeadContactUsDto.Phone)
                    || !IsValidPhoneNumber(LeadContactUsDto.Phone)))
                {
                    Response.Cookies.Append("showErrorMsg", "true");
                    return Redirect(HttpContext.Request.Path + queryParam);
                }

                string email = LeadContactUsDto.Email;
                string phone = LeadContactUsDto.Phone;

                if (LeadContactUsDto.ContactType.ToLower() == "phone")
                {
                    if (IsValidEmail(LeadContactUsDto.Email))
                    {
                        email = LeadContactUsDto.Email;
                    }
                    else
                    {
                        email = "";
                    }
                }
                else
                {
                    if (IsValidPhoneNumber(LeadContactUsDto.Phone))
                    {
                        phone = LeadContactUsDto.Phone;
                    }
                    else
                    {
                        phone = "";
                    }
                }

                await _advertisementLeadAppService.AddLead(new AddLeadDto()
                {
                    LeadEmailAddress = email,
                    LeadName = LeadContactUsDto.Name,
                    LeadPhoneNumber = phone,
                    Longitude = !string.IsNullOrWhiteSpace(Longitude) ? Longitude : "",
                    Latitude = !string.IsNullOrWhiteSpace(Latitude) ? Latitude : ""
                }, AdvertisementId, LeadContactUsDto.Notes);

                //var advertisement = await _repository.GetAsync(AdvertisementId);
                //advertisement.LeadScanCount++;

                //await _scanCountRepository.InsertAsync(new ScanCount()
                //{
                //    Date = DateTime.Now,
                //    AdvertisementId = AdvertisementId,
                //    ScanType = Enums.ScanType.Lead,
                //    Longitude = !string.IsNullOrWhiteSpace(Longitude) ? Longitude : "",
                //    Latitude = !string.IsNullOrWhiteSpace(Latitude) ? Latitude : ""
                //});

                Response.Cookies.Append("showSuccessMsg", "true");
                return Redirect(HttpContext.Request.Path + $"?id={AdvertisementId}&location={Longitude},{Latitude}");
            }
            else
            {
                Response.Cookies.Append("showInvalidCaptchaMsg", "true");
                return Redirect(HttpContext.Request.Path + queryParam);
            }

        }

        private bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber)) return false;
            string pattern = @"^(079|078|077)\d{7}$";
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
