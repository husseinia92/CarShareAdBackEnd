using CarShareAd.AdvertisementsSettings;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Threading.Tasks;
using Volo.Abp;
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

        public IndexModel(IRepository<AdvertisementSetting> advertisementSettingRepository,
            IAdvertisementSettingAppService advertisementSettingAppService)
        {
            _advertisementSettingRepository = advertisementSettingRepository;
            _advertisementSettingAppService = advertisementSettingAppService;
        }
        public async Task OnGetAsync()
        {
            var advertisementSetting = await _advertisementSettingRepository.FirstOrDefaultAsync();
            if (advertisementSetting == null)
            {
                Id = Guid.Empty;
            }
            else
            {
                Id = advertisementSetting.Id;
            }
            AdvertisementSetting = ObjectMapper.Map<AdvertisementSetting, CreateUpdateAdvertisementSettingDto>(advertisementSetting);
            await Task.Delay(1000);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Id == Guid.Empty)
            {
                await _advertisementSettingAppService.CreateAsync(AdvertisementSetting);
            }
            else
            {
                await _advertisementSettingAppService.UpdateAsync(Id, AdvertisementSetting);
            }


            TempData["SuccessMessage"] = "Success";
            return RedirectToAction("Index", "AdvertisementsSettings");
        }
    }
}
