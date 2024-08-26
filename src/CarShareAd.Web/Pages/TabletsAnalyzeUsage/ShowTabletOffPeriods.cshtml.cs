using CarShareAd.TabletsAnalyzeUsage;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace CarShareAd.Web.Pages.TabletsAnalyzeUsage
{
    public class ShowTabletOffPeriodsModel : CarShareAdPageModel
    {
        public List<UsagePeriodDto> Periods { get; set; }
        public int TabletUniqueNumber { get; set; }
        public DateTime Date { get; set; }
        public bool HasData { get; set; }

        public async Task OnGetAsync(string periods, int tabletUniqueNumber, DateTime date)
        {
            var deserialize = JsonConvert.DeserializeObject<List<UsagePeriodDto>>(periods);
            Periods = deserialize.Where(e => e.IsOn == false).ToList();
            TabletUniqueNumber = tabletUniqueNumber;
            Date = date;
            HasData = Periods.Count > 0;
        }
    }
}
