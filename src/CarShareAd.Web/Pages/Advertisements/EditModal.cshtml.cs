using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CarShareAd.Advertisements;
using System.IO;
using Volo.Abp.BlobStoring;
using CarShareAd.AdvertisementsFiles;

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
                string fileType = "_voucher";
                using var voucherStream = new MemoryStream();
                Advertisement.VoucherFile!.CopyTo(voucherStream);
                var voucherBytes = voucherStream.ToArray();
                var visibility = await _advertisementAppService.CheckAdvertisementVisibilityFeatures(Id);

                ArchiveFileDto archiveFileDto = await _advertisementFileService.ArchiveFileAsync(Id,
                         fileType, visibility.VoucherFileName);

                if (archiveFileDto.Success || !visibility.IsVoucherEnabled) 
                {
                    FileBaseResponseDto deleteFileBaseResponseDto =
                        await _advertisementFileService.DeleteFileAsync(Id, fileType,
                        visibility.VoucherFileName);

                    if (deleteFileBaseResponseDto.Success)
                    {
                        try
                        {
                            await _advertisementFileService.SaveFileAsync(Id, voucherBytes,
                                fileType, Advertisement.VoucherFile.FileName);
                        }
                        catch (Exception)
                        {
                            if (archiveFileDto.Success)
                            {
                                await _advertisementFileService.RestoreFileAsync(Id, fileType,
                                    visibility.VoucherFileName, archiveFileDto.RestoreIdentifier);
                            }
                            
                            throw;
                        }
                    }
                }    
            }

            await _advertisementAppService.UpdateAsync(Id, Advertisement);

            return NoContent();
        }
    }
}
