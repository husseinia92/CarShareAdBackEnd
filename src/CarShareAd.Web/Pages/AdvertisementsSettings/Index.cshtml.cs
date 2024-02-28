using CarShareAd.AdvertisementsSettings;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace CarShareAd.Web.Pages.AdvertisementsSettings
{
    public class IndexModel : CarShareAdPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public CreateUpdateAdvertisementSettingDto AdvertisementSetting { get; set; }
        private readonly IRepository<AdvertisementSetting> _advertisementSettingRepository;
        private readonly IAdvertisementSettingAppService _advertisementSettingAppService;
        public IndexModel(IRepository<AdvertisementSetting> advertisementSettingRepository, IAdvertisementSettingAppService advertisementSettingAppService)
        {
            _advertisementSettingRepository = advertisementSettingRepository;
            _advertisementSettingAppService = advertisementSettingAppService;

        }
        public async void OnGet()
        {
            var advertisementSetting = await _advertisementSettingRepository.FirstOrDefaultAsync();
            var advertisementSettingDto = ObjectMapper.Map<AdvertisementSetting, CreateUpdateAdvertisementSettingDto>(advertisementSetting);
            AdvertisementSetting = advertisementSettingDto;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _advertisementSettingAppService.UpdateAsync(GuidGenerator.Create(), AdvertisementSetting);
            return NoContent();
        }
    }
}
