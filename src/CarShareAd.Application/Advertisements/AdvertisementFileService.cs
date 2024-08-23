using CarShareAd.AdvertisementsFiles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.BlobStoring;

namespace CarShareAd.Advertisements
{
    public class AdvertisementFileService(IBlobContainer<AdvertisementContainer> blobContainer,
        IBlobContainer<ArchiveAdvertisementContainer> archiveBlobContainer) : IAdvertisementFileService
    {
        private readonly IBlobContainer<AdvertisementContainer> _blobContainer = blobContainer;
        private readonly IBlobContainer<ArchiveAdvertisementContainer> _archiveBlobContainer = archiveBlobContainer;

        public async Task<ArchiveFileDto> ArchiveFileAsync(Guid id, string voucherOrAdvertisement,
            string fileName)
        {
            ArchiveFileDto result = new();
            var blobName = string.Concat(id, voucherOrAdvertisement, Path.GetExtension(fileName)).ToString();
            var exists = await _blobContainer.ExistsAsync(blobName);
            if (exists)
            {
                var bytes = await _blobContainer.GetAllBytesAsync(blobName);
                string restoreIdentifier = $"{DateTime.Now:yyyy-MM-dd-HH-mm-ss}";
                string newBlobName = $"{restoreIdentifier}_{blobName}";
                await _archiveBlobContainer.SaveAsync(newBlobName, bytes);
                result.Success = true;
                result.RestoreIdentifier = restoreIdentifier;
            }

            return result;
        }

        public async Task<FileBaseResponseDto> DeleteFileAsync(Guid id, string voucherOrAdvertisement, string fileName)
        {
            FileBaseResponseDto result = new();
            var blobName = string.Concat(id, voucherOrAdvertisement, Path.GetExtension(fileName)).ToString();
            await _blobContainer.DeleteAsync(blobName);
            result.Success = true;
            return result;
        }

        public async Task RestoreFileAsync(Guid id, string voucherOrAdvertisement,
            string fileName, string restoreIdentifier)
        {
            var originalBlobName = string.Concat(id, voucherOrAdvertisement, Path.GetExtension(fileName)).ToString();
            var restoreBlobName = $"{restoreIdentifier}_{originalBlobName}";
            var exists = await _archiveBlobContainer.ExistsAsync(restoreBlobName);
            if (exists)
            {
                var bytes = await _archiveBlobContainer.GetAllBytesAsync(restoreBlobName);
                await _blobContainer.SaveAsync(originalBlobName, bytes);
            }
        }

        public async Task SaveFileAsync(Guid id, byte[] bytes,
           string voucherOrAdvertisement, string fileName)
        {
            var blobName = string.Concat(id, voucherOrAdvertisement, Path.GetExtension(fileName)).ToString();
            await _blobContainer.SaveAsync(blobName, bytes, true);
        }
    }
}
