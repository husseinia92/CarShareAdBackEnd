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
        private readonly IAdvertisementMobileAppService _advertisementMobileAppService;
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
        public Task Delete(Guid id, Guid tabletId) // for delete notification, to remove ad & tablet binding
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
        public async Task<DownloadResourceMobileDto> Download(Guid id)
        {
            return await _advertisementMobileAppService.Download(id, true);            
        }
        [HttpDelete]
        [Route("DeleteAll/{tabletId}")] // for flush notification, to remove all ads binding with tablet
        public Task DeleteAll(Guid tabletId)
        {
            return _advertisementMobileAppService.DeleteAllAsync(tabletId);
        }
    }
}
