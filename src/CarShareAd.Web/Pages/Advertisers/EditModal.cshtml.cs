using System;
using System.Threading.Tasks;
using CarShareAd.Advertisers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Volo.Abp.ObjectMapping;

namespace CarShareAd.Web.Pages.Advertisers
{
    public class EditModalModel : CarShareAdPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public CreateUpdateAdvertiserDto Advertiser { set; get; }
        private readonly IAdvertiserAppService _advertiserAppService;

        public EditModalModel(IAdvertiserAppService advertiserAppService)
        {
            _advertiserAppService = advertiserAppService;
        }

        public async Task OnGetAsync()
        {
            var advertiserDto = await _advertiserAppService.GetAsync(Id);
            Advertiser = ObjectMapper.Map<AdvertiserDto, CreateUpdateAdvertiserDto>(advertiserDto);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _advertiserAppService.UpdateAsync(Id, Advertiser);
            return NoContent();
        }
    }
}
