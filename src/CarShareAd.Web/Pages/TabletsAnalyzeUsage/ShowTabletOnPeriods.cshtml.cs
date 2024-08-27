using CarShareAd.TabletsAnalyzeUsage;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarShareAd.Web.Pages.TabletsAnalyzeUsage
{
    public class ShowTabletOnPeriodsModel : CarShareAdPageModel
    {
        public List<UsagePeriodDto> Periods { get; set; }
        public int TabletUniqueNumber { get; set; }
        public DateTime Date { get; set; }
        public bool HasData { get; set; }

        public async Task OnGetAsync(string periods, int tabletUniqueNumber, DateTime date)
        {
            var deserializePeriods = JsonConvert.DeserializeObject<List<UsagePeriodDto>>(periods);
            var processedOnPeriods = new List<UsagePeriodDto>();
            DateTime? currentStart = null;

            for (int i = 0; i < deserializePeriods.Count; i++)
            {
                var period = deserializePeriods[i];

                if (period.IsOn)
                {
                    if (currentStart == null)
                    {
                        currentStart = period.StartTime;
                    }

                    if (i == deserializePeriods.Count - 1)
                    {
                        processedOnPeriods.Add(new UsagePeriodDto
                        {
                            StartTime = currentStart.Value,
                            EndTime = period.EndTime,
                            IsOn = true
                        });
                    }
                }
                else
                {
                    if (currentStart != null)
                    {
                        processedOnPeriods.Add(new UsagePeriodDto
                        {
                            StartTime = currentStart.Value,
                            EndTime = period.StartTime,
                            IsOn = true
                        });
                        currentStart = null;
                    }
                }
            }

            Periods = processedOnPeriods;
            TabletUniqueNumber = tabletUniqueNumber;
            Date = date;
            HasData = Periods.Count > 0;
        }
    }
}
