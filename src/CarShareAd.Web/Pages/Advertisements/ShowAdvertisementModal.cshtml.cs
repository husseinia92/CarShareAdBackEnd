using CarShareAd.Advertisements;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.IO;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class ShowAdvertisementModalModel(IAdvertisementAppService advertisementAppService) : CarShareAdPageModel
    {
        private readonly IAdvertisementAppService _advertisementAppService = advertisementAppService;

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }
        public string AdvertisementFileUrl { get; set; }
        public string ErrorMsg { get; set; }
        public bool IsVideo { get; set; }
        public async Task OnGetAsync()
        {
            var advertisementFile = await _advertisementAppService.DownloadResource(Id, "_advertisement");
            if (advertisementFile != null && advertisementFile.Success)
            {
                using var memoryStream = new MemoryStream();
                advertisementFile.File.CopyTo(memoryStream);
                if (advertisementFile.IsVideo) 
                {
                    AdvertisementFileUrl = "data:video/mp4;base64," + Convert.ToBase64String(memoryStream.ToArray());
                    IsVideo = true;
                }
                else
                {
                    AdvertisementFileUrl = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
                }
            }
            else
            {
                ErrorMsg = "FailedToDownloadAdvertisement";
            }
        }
    }
}
