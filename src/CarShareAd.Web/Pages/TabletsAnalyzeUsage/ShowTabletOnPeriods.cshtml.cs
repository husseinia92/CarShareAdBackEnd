using CarShareAd.Tablets;
using CarShareAd.TabletsAnalyzeUsage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Web.Pages.TabletsAnalyzeUsage
{
    public class ShowTabletOnPeriodsModel : CarShareAdPageModel
    {
        private readonly ITabletAnalyzeUsageAppService _tabletAnalyzeUsageAppService;
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        public List<UsagePeriodDto> Periods { get; set; }
        public int TabletUniqueNumber { get; set; }
        public DateTime Date { get; set; }
        public bool HasData { get; set; }
        public double TotalOnHours { get; set; }
        public double TotalOnMinutes { get; set; }

        public ShowTabletOnPeriodsModel(ITabletAnalyzeUsageAppService tabletAnalyzeUsageAppService,
            IRepository<Tablet, Guid> tabletRepository)
        {
            _tabletAnalyzeUsageAppService = tabletAnalyzeUsageAppService;
            _tabletRepository = tabletRepository;
        }

        public async Task OnGetAsync(int tabletUniqueNumber, DateTime date)
        {
            var tablet = await _tabletRepository
                .GetAsync(e => e.UniqueNumber ==  tabletUniqueNumber);
            var result = await _tabletAnalyzeUsageAppService
                .GetListAsync(new TabletAnalyzeUsageSearchFilterDto() { 
                    EndDate = date,
                    StartDate = date,
                    MaxResultCount = 1, // it's just for 1 day
                    TabletId = Convert.ToString(tablet.Id)!,
                    Sorting = "CreationTime desc"
                });

            var onPeriods = result.Items.FirstOrDefault()!.Periods.Where(e => e.IsOn == true).ToList();
            var processedOnPeriods = new List<UsagePeriodDto>();
            DateTime? currentStart = null;

            for (int i = 0; i < onPeriods.Count; i++)
            {
                var period = onPeriods[i];

                if (period.IsOn)
                {
                    if (currentStart == null)
                    {
                        currentStart = period.StartTime;
                    }

                    if (i == onPeriods.Count - 1)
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
            TotalOnHours = Math.Round(Periods.Sum(period => period.DurationHours), 2);
            TotalOnMinutes = Math.Round(Periods.Sum(period => period.DurationMinutes), 2);
        }
    }
}
