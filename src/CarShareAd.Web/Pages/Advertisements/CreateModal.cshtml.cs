using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Volo.Abp.BlobStoring;
using Volo.Abp.Users;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class CreateModalModel : CarShareAdPageModel
    {
        [BindProperty]
        public CreateAdvertisementDto Advertisement { get; set; }
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IAdvertiserAppService _advertiserAppService;
        private readonly IBlobContainer<AdvertisementContainer> _blobContainer;
        private readonly IBlobContainer<ArchiveAdvertisementContainer> _archiveBlobContainer;
        public List<SelectListItem> advertisersList { get; set; }

        public CreateModalModel(IAdvertisementAppService advertisementAppService,
            IAdvertiserAppService advertiserAppService,
            IBlobContainer<AdvertisementContainer> blobContainer,
            IBlobContainer<ArchiveAdvertisementContainer> archiveBlobContainer)
        {
            _advertisementAppService = advertisementAppService;
            _advertiserAppService = advertiserAppService;
            _blobContainer = blobContainer;
            _archiveBlobContainer = archiveBlobContainer;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Advertisement = new CreateAdvertisementDto();
            advertisersList = await GetAdvertisers();
            return Page();
        }

        private async Task<List<SelectListItem>> GetAdvertisers()
        {
            var advertisers = await _advertiserAppService.GetAllActiveAsync();

            var selectList = new List<SelectListItem>();

            foreach (var advertiser in advertisers)
            {
                selectList.Add(new SelectListItem(advertiser.Name, advertiser.Id.ToString()));
            }

            return selectList;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            AdvertisementFileUtility advertisementFileUtility = new(_blobContainer, _archiveBlobContainer);
            Advertisement.FileName = Advertisement.AdvertisementFile.FileName;
            bool isVoucherEnabled = false;
            if (Advertisement.EnableVoucher && Advertisement.VoucherFile != null
                && Advertisement.VoucherFile.Length > 0)
            {
                Advertisement.VoucherFileName = Advertisement.VoucherFile.FileName;
                isVoucherEnabled = true;
            }
            var advertisement = await _advertisementAppService.CreateAsync(Advertisement);
            using var stream = new MemoryStream();
            Advertisement.AdvertisementFile.CopyTo(stream);
            var bytes = stream.ToArray();
            await advertisementFileUtility.SaveFileAsync(advertisement.Id, bytes,
                "_advertisement", Advertisement.AdvertisementFile.FileName);
            if (isVoucherEnabled)
            {
                using var voucherStream = new MemoryStream();
                Advertisement.VoucherFile!.CopyTo(voucherStream);
                var voucherBytes = voucherStream.ToArray();
                await advertisementFileUtility.SaveFileAsync(advertisement.Id,
                    voucherBytes, "_voucher", Advertisement.VoucherFile.FileName);
            }

            return NoContent();
        }
    }
}
