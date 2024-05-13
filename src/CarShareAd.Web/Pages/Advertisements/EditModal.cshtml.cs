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
        private readonly IAdvertisementFileService _advertisementFileService;

        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }
        [BindProperty(SupportsGet = true)]
        public UpdateAdvertisementDto Advertisement { get; set; }
        public EditModalModel(IAdvertisementAppService advertisementAppService,
            IAdvertisementFileService advertisementFileService)
        {
            _advertisementAppService = advertisementAppService;
            _advertisementFileService = advertisementFileService;
        }

        public async Task OnGetAsync()
        {
            var advertiserDto = await _advertisementAppService.GetAsync(Id);
            Advertisement = ObjectMapper.Map<AdvertisementDto, UpdateAdvertisementDto>(advertiserDto);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            bool isVoucherEnabled = false;
            if (Advertisement.EnableVoucher && Advertisement.VoucherFile != null
                && Advertisement.VoucherFile.Length > 0)
            {
                Advertisement.VoucherFileName = Advertisement.VoucherFile.FileName;
                isVoucherEnabled = true;
            }

            if (isVoucherEnabled)
            {
                bool archived = false;
                bool deleted = false;
                string restoreIdentifier = "";
                using var voucherStream = new MemoryStream();
                Advertisement.VoucherFile!.CopyTo(voucherStream);
                var voucherBytes = voucherStream.ToArray();

                var visibility = await _advertisementAppService.CheckAdvertisementVisibilityFeatures(Id);
                if (visibility.IsVoucherEnabled)
                {
                    restoreIdentifier = await _advertisementFileService.ArchiveFileAsync(Id,
                        "_voucher", visibility.VoucherFileName);
                    archived = true;
                }

                if (archived) 
                {
                    await _advertisementFileService.DeleteFileAsync(Id, "_voucher",
                        visibility.VoucherFileName);
                    deleted = true;
                }

                try
                {
                    await _advertisementFileService.SaveFileAsync(Id, voucherBytes,
                        "_voucher", Advertisement.VoucherFile.FileName);
                }
                catch (Exception)
                {
                    if (deleted) 
                    {
                        await _advertisementFileService.RestoreFileAsync(Id, "_voucher",
                            visibility.VoucherFileName, restoreIdentifier);
                    }
                    throw;
                }    
            }

            await _advertisementAppService.UpdateAsync(Id, Advertisement);

            return NoContent();
        }
    }
}
