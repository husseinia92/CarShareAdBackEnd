using CarShareAd.TabletsAnalyzeUsage;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using CarShareAd.Tablets;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Web.Pages.TabletsAnalyzeUsage
{
    public class ShowTabletOffPeriodsModel : CarShareAdPageModel
    {
        private readonly ITabletAnalyzeUsageAppService _tabletAnalyzeUsageAppService;
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        public List<UsagePeriodDto> Periods { get; set; }
        public int TabletUniqueNumber { get; set; }
        public DateTime Date { get; set; }
        public bool HasData { get; set; }
        public double TotalOffHours { get; set; }
        public double TotalOffMinutes { get; set; }

        public ShowTabletOffPeriodsModel(ITabletAnalyzeUsageAppService tabletAnalyzeUsageAppService,
            IRepository<Tablet, Guid> tabletRepository)
        {
            _tabletAnalyzeUsageAppService = tabletAnalyzeUsageAppService;
            _tabletRepository = tabletRepository;
        }

        public async Task OnGetAsync(int tabletUniqueNumber, DateTime date)
        {
            var tablet = await _tabletRepository
               .GetAsync(e => e.UniqueNumber == tabletUniqueNumber);
            var result = await _tabletAnalyzeUsageAppService
                .GetListAsync(new TabletAnalyzeUsageSearchFilterDto()
                {
                    EndDate = date,
                    StartDate = date,
                    MaxResultCount = 1, // it's just for 1 day
                    TabletId = Convert.ToString(tablet.Id)!,
                    Sorting = "CreationTime desc"
                });

            Periods = result.Items.FirstOrDefault()!.Periods.Where(e => e.IsOn == false).Where(e => e.IsOn == false).ToList();
            TabletUniqueNumber = tabletUniqueNumber;
            Date = date;
            HasData = Periods.Count > 0;
            TotalOffHours = Math.Round(Periods.Sum(period => period.DurationHours), 2);
            TotalOffMinutes = Math.Round(Periods.Sum(period => period.DurationMinutes), 2);
        }
    }
}
