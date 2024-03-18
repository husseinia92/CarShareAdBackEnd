using System;
using System.Collections;
using System.IO;
using System.IO.Pipelines;
using System.Threading.Tasks;
using CarShareAd.Advertisements;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.StaticFiles;

namespace CarShareAd.Web.Pages.Voucher
{
    public class IndexModel : CarShareAdPageModel
    {
        [BindProperty]
        public string Image { get; set; }
        private readonly IAdvertisementAppService _advertisementAppService;
        public IndexModel(IAdvertisementAppService advertisementAppService)
        {
            _advertisementAppService = advertisementAppService;
        }

        public async Task OnGet([FromRoute] Guid Id)
        {
            var downloadVoucherDto = await _advertisementAppService.DownloadVoucher(Id);
            using (var memoryStream = new MemoryStream())
            {
                downloadVoucherDto.File.CopyTo(memoryStream);
                Image = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
            }

            
        }
    }
}
