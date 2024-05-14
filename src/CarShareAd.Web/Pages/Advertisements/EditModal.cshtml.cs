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
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }
        [BindProperty(SupportsGet = true)]
        public UpdateAdvertisementDto Advertisement { get; set; }
        public EditModalModel(IAdvertisementAppService advertisementAppService)
        {
            _advertisementAppService = advertisementAppService;
        }

        public async Task OnGetAsync()
        {
            var advertiserDto = await _advertisementAppService.GetAsync(Id);
            Advertisement = ObjectMapper.Map<AdvertisementDto, UpdateAdvertisementDto>(advertiserDto);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _advertisementAppService.UpdateAsync(Id, Advertisement);
            return NoContent();
        }
    }
}
