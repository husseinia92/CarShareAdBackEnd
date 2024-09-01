using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using CarShareAd.Vehicles;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.Extensions.Localization;
using CarShareAd.Tablets;
using System.Linq;

namespace CarShareAd.Web.Pages.TabletsAnalyzeUsage
{
    public class IndexModel : CarShareAdPageModel
    {
        public string TabletId { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }
        public List<SelectListItem> TabletsDropdownItems { get; set; } = [];

        private readonly ITabletAppService _tabletAppService;
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;

        public IndexModel(ITabletAppService tabletAppService,
            IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _tabletAppService = tabletAppService;
            _stringLocalizer = stringLocalizer;
        }

        public async Task OnGetAsync()
        {
            var tablets = await _tabletAppService.GetAllTabletsAsync();
            var orderedTablets = tablets.OrderByDescending(e => e.UniqueNumber).ToList();
            var recentTablet = tablets.MaxBy(e => e.UniqueNumber);
            var cts = new CancellationTokenSource();
            foreach (var tablet in orderedTablets)
            {
                var item = new SelectListItem()
                {
                    Value = Convert.ToString(tablet.Id),
                    Text = $"{tablet.UniqueNumber} - {tablet.DriverName} - {tablet.DriverPhoneNumber}",
                    Selected = tablet == recentTablet
                };
                TabletsDropdownItems.Add(item);
            }
        }
    }
}
