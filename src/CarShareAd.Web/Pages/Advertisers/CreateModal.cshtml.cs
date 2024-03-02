using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using CarShareAd.Advertisers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Form;

namespace CarShareAd.Web.Pages.Advertisers
{
    public class CreateModalModel : CarShareAdPageModel
    {
        [BindProperty]
        public CreateUpdateAdvertiserDto CreateUpdateAdvertiserDto { set; get; }
        private readonly IAdvertiserAppService _advertiserAppService;

        public CreateModalModel(IAdvertiserAppService advertiserAppService)
        {
            _advertiserAppService = advertiserAppService;
        }

        public void OnGet()
        {
            CreateUpdateAdvertiserDto = new CreateUpdateAdvertiserDto();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            await _advertiserAppService.CreateAsync(CreateUpdateAdvertiserDto);
            return NoContent();
        }
    }
}
