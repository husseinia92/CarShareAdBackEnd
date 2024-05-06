using CarShareAd.Advertisements;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.IO;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class ShowVoucherModalModel(IAdvertisementAppService advertisementAppService) : CarShareAdPageModel
    {
        private readonly IAdvertisementAppService _advertisementAppService = advertisementAppService;

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }
        public string VoucherFileUrl { get; set; }
        public string ErrorMsg { get; set; }
        public async Task OnGetAsync()
        {
            var voucherFile = await _advertisementAppService.DownloadResource(Id, "_voucher");
            if (voucherFile != null && voucherFile.Success)
            {
                using var memoryStream = new MemoryStream();
                voucherFile.File.CopyTo(memoryStream);
                VoucherFileUrl = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
            }
            else
            {
                var visibility = await _advertisementAppService.CheckAdvertisementVisibilityFeatures(Id);
                if (visibility != null && visibility.IsVoucherEnabled)
                {
                    ErrorMsg = "FailedToDownloadVoucher";
                }
                else
                {
                    ErrorMsg = "VoucherFeatureIsDisabled";
                }
            }
        }
    }
}
