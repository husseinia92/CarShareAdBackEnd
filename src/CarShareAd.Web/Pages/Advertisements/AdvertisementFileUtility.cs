using System.IO;
using System.Threading.Tasks;
using System;
using CarShareAd.Advertisements;
using Volo.Abp.BlobStoring;

namespace CarShareAd.Web.Pages.Advertisements
{
    public class AdvertisementFileUtility
    {
        private readonly IBlobContainer<AdvertisementContainer> _blobContainer;
        private readonly IBlobContainer<ArchiveAdvertisementContainer> _archiveBlobContainer;
        public AdvertisementFileUtility(IBlobContainer<AdvertisementContainer> blobContainer,
            IBlobContainer<ArchiveAdvertisementContainer> archiveBlobContainer)
        {
            _blobContainer = blobContainer;
            _archiveBlobContainer = archiveBlobContainer;
        }

        public async Task SaveFileAsync(Guid id, byte[] bytes,
            string voucherOrAdvertisement, string fileName)
        {
            var blobName = string.Concat(id, voucherOrAdvertisement, Path.GetExtension(fileName)).ToString();
            await _blobContainer.SaveAsync(blobName, bytes);
        }

        public async Task<string> ArchiveFileAsync(Guid id, string voucherOrAdvertisement, string fileName)
        {
            var blobName = string.Concat(id, voucherOrAdvertisement, Path.GetExtension(fileName)).ToString();
            var exists = await _blobContainer.ExistsAsync(blobName);
            if (exists)
            {
                var bytes = await _blobContainer.GetAllBytesAsync(blobName);
                string restoreIdentifier = $"{DateTime.Now:yyyy-MM-dd-HH-mm-ss}";
                string newBlobName = $"{restoreIdentifier}_{blobName}";
                await _archiveBlobContainer.SaveAsync(newBlobName, bytes);
                return restoreIdentifier;
            }

            return "";
        }

        public async Task DeleteFileAsync(Guid id, string voucherOrAdvertisement, string fileName)
        {
            var blobName = string.Concat(id, voucherOrAdvertisement, Path.GetExtension(fileName)).ToString();
            await _blobContainer.DeleteAsync(blobName);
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
    }
}
