using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarShareAd.Advertisements;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace CarShareAd.Controllers.Advertisements
{
    [Route("api/app/advertisement-mobile")]
    public class AdvertisementMobileController : CarShareAdController
    {
        protected readonly IAdvertisementMobileAppService _advertisementMobileAppService;
        private readonly FileExtensionContentTypeProvider _contentTypeProvider;
        public AdvertisementMobileController(IAdvertisementMobileAppService advertisementMobileAppService)
        {
            _advertisementMobileAppService = advertisementMobileAppService;
            _contentTypeProvider = new FileExtensionContentTypeProvider();
        }
        [HttpGet]
        public Task<AdvertisementMobileDto> Get(Guid id, Guid tabletId)
        {
            return _advertisementMobileAppService.GetAsync(id, tabletId);
        }
        [HttpDelete]
        public Task Delete(Guid id, Guid tabletId)
        {
            return _advertisementMobileAppService.DeleteAsync(id, tabletId);
        }
        [HttpGet]
        [Route("list")]
        public Task<List<AdvertisementMobileDto>> List(GetAdvertisementListMobileDto input)
        {
            return _advertisementMobileAppService.List(input);
        }
        [HttpGet]
        [Route("download/{id}")]
        public async Task<FileStreamResult> Download(Guid id)
        {
            var advertisementFile = await _advertisementMobileAppService.Download(id);
            var stream = new MemoryStream();
            await advertisementFile.File.CopyToAsync(stream);
            stream.Position = 0;
            if (!_contentTypeProvider.TryGetContentType(advertisementFile.FileName, out var contentType))
            {
                contentType = "application/octet-stream"; // Default content type
            }
            var fileName = id.ToString();

            return new FileStreamResult(stream, contentType)
            { 
            FileDownloadName = fileName,
            };
        }
    }
}
