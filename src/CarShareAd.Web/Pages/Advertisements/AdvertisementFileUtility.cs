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

        public async Task ArchiveFileAsync(Guid id, byte[] bytes,
            string voucherOrAdvertisement, string fileName)
        {
            var blobName = string.Concat(id, voucherOrAdvertisement, Path.GetExtension(fileName)).ToString();
            var exists = await _blobContainer.ExistsAsync(blobName);
            if (exists)
            {
                string newBlobName = $"{DateTime.Now:yyyy-MM-dd-HH-mm-ss}_{blobName}";
                await _archiveBlobContainer.SaveAsync(newBlobName, bytes);
                await _blobContainer.DeleteAsync(blobName);
            }
        }
    }
}
