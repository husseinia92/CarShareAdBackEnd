using CarShareAd.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.Tablets
{
    public class IndexModel : CarShareAdPageModel
    {
        public int TabletNatureType { get; set; }
        public List<SelectListItem> TabletNatureTypes { get; set; } = [];
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;

        public IndexModel(IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public async Task OnGetAsync()
        {
            TabletNatureTypes.Add(new SelectListItem()
            {
                Text = _stringLocalizer.GetString("TabletNatureTypeAll"),
                Value = "0",
                Selected = true
            });
            var values = Enum.GetValues(typeof(TabletNatureType)).Cast<TabletNatureType>()
                .Where(e => e != Enums.TabletNatureType.None);
            foreach (var value in values)
            {
                TabletNatureTypes.Add(new SelectListItem()
                {
                    Text = _stringLocalizer.GetString($"Enum:TabletNatureType.{(int)value}"),
                    Value = Convert.ToString((int)value)
                });
            }
        }
    }
}
