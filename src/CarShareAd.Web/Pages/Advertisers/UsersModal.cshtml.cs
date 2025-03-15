using System.Threading.Tasks;
using CarShareAd.Advertisers;
using System.Collections.Generic;
using System;

namespace CarShareAd.Web.Pages.Advertisers
{
    public class UsersModalModel : CarShareAdPageModel
    {
        private readonly IAdvertiserAppService _advertiserAppService;

        public List<AdvertiserUserDto> AdvertiserUsers { get; set; }
        public AdvertiserDto Advertiser { get; set; }

        public UsersModalModel(IAdvertiserAppService advertiserAppService)
        {
            _advertiserAppService = advertiserAppService;
        }

        public async Task OnGetAsync(Guid id)
        {
            Advertiser = await _advertiserAppService.GetAsync(id);
            AdvertiserUsers = await _advertiserAppService.GetAdvertiserUsersByIdAsync(id);
        }
    }
}
