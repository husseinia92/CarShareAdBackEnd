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

        public List<SelectListItem> advertisersList { get; set; }
        public CreateModalModel(IAdvertisementAppService advertisementAppService, IAdvertiserAppService advertiserAppService, IBlobContainerFactory blobContainerFactory, IBlobContainer<AdvertisementContainer> blobContainer)
        {
            _advertisementAppService = advertisementAppService;
            _advertiserAppService = advertiserAppService;
            _blobContainer = blobContainer;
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
        private async Task<List<SelectListItem>> GetAdvertisementTypes()
        {
            var selectList = new List<SelectListItem>
            {
                new SelectListItem(AdvertismentType.Image.ToString(), ((int)AdvertismentType.Image).ToString()),
                new SelectListItem(AdvertismentType.Video.ToString(), ((int)AdvertismentType.Video).ToString())
            };

            return selectList;
        }
        private async Task SaveFileAsync(Guid id,byte[] bytes, string voucherOrAdvertisimenet,string fileName)
        {
            var blobName = string.Concat(id, voucherOrAdvertisimenet, Path.GetExtension(fileName)).ToString();
            await _blobContainer.SaveAsync(blobName, bytes);
        }
        public async Task<IActionResult> OnPostAsync()
        {
            
            try
            {
                Advertisement.FileName = Advertisement.AdvertisementFile.FileName;
                Advertisement.VoucherFileName = Advertisement.VoucherFile.FileName;
                var advertisement = await _advertisementAppService.CreateAsync(Advertisement);
                using var stream = new MemoryStream();
                Advertisement.AdvertisementFile.CopyTo(stream);
                var bytes = stream.ToArray();
                await SaveFileAsync(advertisement.Id,bytes, "_advertisement", Advertisement.AdvertisementFile.FileName);
                if (Advertisement.EnableVoucher && Advertisement.VoucherFile.Length > 0)
                {
                    using var voucherStream = new MemoryStream();
                    Advertisement.VoucherFile.CopyTo(voucherStream);
                    var voucherBytes = voucherStream.ToArray();
                    await SaveFileAsync(advertisement.Id, voucherBytes, "_voucher", Advertisement.VoucherFile.FileName);
                }

            }
            catch (System.Exception ex)
            {

                throw;
            }

            return NoContent();

        }
    }
}
