using CarShareAd.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.TabletsHealth
{
    public class IndexModel : CarShareAdPageModel
    {
        [DataType(DataType.DateTime)]
        public DateTime HealthStartDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime HealthEndDate { get; set; }
        public int HealthType { get; set; }
        public List<SelectListItem> HealthTypes { get; set; } = [];
        private readonly IStringLocalizer<Localization.CarShareAdResource> _stringLocalizer;
        public IndexModel(IStringLocalizer<Localization.CarShareAdResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public async Task OnGetAsync()
        {
            HealthTypes.Add(new SelectListItem() { 
                Text = _stringLocalizer.GetString("HealthTypeSelectAll"),
                Value = "0",
                Selected = true
            });
            var values = Enum.GetValues(typeof(HealthType)).Cast<HealthType>();
            foreach (var value in values)
            {
                HealthTypes.Add(new SelectListItem() { 
                    Text = _stringLocalizer.GetString($"Enum:HealthType.{(int)value}"),
                    Value = Convert.ToString((int)value)
                });
            }
        }
    }
}
