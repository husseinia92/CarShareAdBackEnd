using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using CarShareAd.Tablets;

namespace CarShareAd.Web.Pages.Tablets
{
    public class EditModalModel : CarShareAdPageModel
    {
        [HiddenInput]
        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        [BindProperty]
        public CreateUpdateTabletDto Tablet { get; set; }

        private readonly ITabletAppService _tabletAppService;

        public EditModalModel(ITabletAppService tabletAppService)
        {
            _tabletAppService = tabletAppService;
        }

        public async Task OnGetAsync()
        {
            var tabletDto = await _tabletAppService.GetAsync(Id);
            Tablet = ObjectMapper.Map<TabletDto, CreateUpdateTabletDto>(tabletDto);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _tabletAppService.UpdateAsync(Id, Tablet);
            return NoContent();
        }
    }
}
