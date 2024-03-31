using System;
using System.Collections;
using System.IO;
using System.IO.Pipelines;
using System.Threading.Tasks;
using CarShareAd.Advertisements;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.StaticFiles;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Web.Pages.Voucher
{
    public class IndexModel : CarShareAdPageModel
    {
        [BindProperty]
        public string Image { get; set; }
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IRepository<Advertisement, Guid> _repository;
        public IndexModel(IAdvertisementAppService advertisementAppService, IRepository<Advertisement, Guid> repository)
        {
            _advertisementAppService = advertisementAppService;
            _repository = repository;
        }

        public async Task OnGet([FromRoute] Guid Id)
        {
            var isRefresh = Request.Cookies["isRefresh"];
            var downloadVoucherDto = await _advertisementAppService.DownloadResource(Id, "_voucher");
            using (var memoryStream = new MemoryStream())
            {
                downloadVoucherDto.File.CopyTo(memoryStream);
                Image = "data:image/jpeg;base64," + Convert.ToBase64String(memoryStream.ToArray());
            }

            if (string.IsNullOrEmpty(isRefresh))
            {
                Response.Cookies.Append("isRefresh", "true");
                var advertisement = await _repository.GetAsync(Id);
                advertisement.VoucherScanCount = advertisement.VoucherScanCount + 1;
            }
        }

    }
}
