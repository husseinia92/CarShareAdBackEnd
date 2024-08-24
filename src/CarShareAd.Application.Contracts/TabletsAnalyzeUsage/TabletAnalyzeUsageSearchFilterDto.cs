using System;
using Volo.Abp.Application.Dtos;

namespace CarShareAd.TabletsAnalyzeUsage
{
    public class TabletAnalyzeUsageSearchFilterDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
        public string TabletId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsFilteringByStartDate
        {
            get
            {
                return StartDate != null && StartDate != DateTime.MinValue && StartDate != DateTime.MaxValue;
            }
        }

        public bool IsFilteringByEndDate
        {
            get
            {
                return EndDate != null && EndDate != DateTime.MinValue && EndDate != DateTime.MaxValue;
            }
        }

        public bool IsFilteringByTabletId
        {
            get
            {
                return !string.IsNullOrWhiteSpace(TabletId);
            }
        }

        public bool IsAnyFilterApplied
        {
            get
            {
                return IsFilteringByTabletId
                    || IsFilteringByStartDate
                    || IsFilteringByEndDate;
            }
        }
    }
}
