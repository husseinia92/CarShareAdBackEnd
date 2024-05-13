using CarShareAd.AdvertisementsFiles;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Advertisements
{
    public interface IAdvertisementFileService
    {
        Task SaveFileAsync(Guid id, byte[] bytes,
            string voucherOrAdvertisement, string fileName);
        Task<ArchiveFileDto> ArchiveFileAsync(Guid id, string voucherOrAdvertisement, string fileName);
        Task<FileBaseResponseDto> DeleteFileAsync(Guid id, string voucherOrAdvertisement, string fileName);
        Task RestoreFileAsync(Guid id, string voucherOrAdvertisement,
            string fileName, string restoreIdentifier);
    }
}
