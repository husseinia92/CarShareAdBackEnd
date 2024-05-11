using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CarShareAd.Advertisements;
using System.IO;
using Volo.Abp.BlobStoring;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class EditModalModel : CarShareAdPageModel
    {
        private readonly IAdvertisementAppService _advertisementAppService;
        private readonly IBlobContainer<AdvertisementContainer> _blobContainer;
        private readonly IBlobContainer<ArchiveAdvertisementContainer> _archiveBlobContainer;

        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }
        [BindProperty(SupportsGet = true)]
        public UpdateAdvertisementDto Advertisement { get; set; }
        public EditModalModel(IAdvertisementAppService advertisementAppService,
            IBlobContainer<AdvertisementContainer> blobContainer,
            IBlobContainer<ArchiveAdvertisementContainer> archiveBlobContainer)
        {
            _advertisementAppService = advertisementAppService;
            _blobContainer = blobContainer;
            _archiveBlobContainer = archiveBlobContainer;
        }

        public async Task OnGetAsync()
        {
            var advertiserDto = await _advertisementAppService.GetAsync(Id);
            Advertisement = ObjectMapper.Map<AdvertisementDto, UpdateAdvertisementDto>(advertiserDto);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            AdvertisementFileUtility advertisementFileUtility = new(_blobContainer, _archiveBlobContainer);
            bool isVoucherEnabled = false;
            if (Advertisement.EnableVoucher && Advertisement.VoucherFile != null
                && Advertisement.VoucherFile.Length > 0)
            {
                Advertisement.VoucherFileName = Advertisement.VoucherFile.FileName;
                isVoucherEnabled = true;
            }
            var updatedAdvertisement = await _advertisementAppService.UpdateAsync(Id, Advertisement);
            if (isVoucherEnabled)
            {
                using var voucherStream = new MemoryStream();
                Advertisement.VoucherFile!.CopyTo(voucherStream);
                var voucherBytes = voucherStream.ToArray();

                var visibility = await _advertisementAppService.CheckAdvertisementVisibilityFeatures(Id);
                if (visibility.IsVoucherEnabled)
                {
                    try
                    {
                        await advertisementFileUtility.ArchiveFileAsync(updatedAdvertisement.Id,
                            voucherBytes, "_voucher", visibility.VoucherFileName);
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }

                await advertisementFileUtility.SaveFileAsync(updatedAdvertisement.Id,
                    voucherBytes, "_voucher", Advertisement.VoucherFile.FileName);
            }
            return NoContent();
        }
    }
}
